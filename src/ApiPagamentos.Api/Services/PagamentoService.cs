using ApiPagamentos.Api.Configuration;
using ApiPagamentos.Api.Models.Requests;
using ApiPagamentos.Api.Models.Responses;
using MercadoPago.Client;
using MercadoPago.Client.Common;
using MercadoPago.Client.Payment;
using MercadoPago.Error;
using MercadoPago.Http;
using MercadoPago.Resource.Payment;
using Microsoft.Extensions.Options;

namespace ApiPagamentos.Api.Services;

public class PagamentoService : IPagamentoService
{
    private const string MetodoPix = "pix";

    private readonly PaymentClient _paymentClient;
    private readonly MercadoPagoSettings _settings;
    private readonly ILogger<PagamentoService> _logger;

    public PagamentoService(
        IOptions<MercadoPagoSettings> settings,
        ILogger<PagamentoService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
        _paymentClient = new PaymentClient();
    }

    public async Task<PagamentoResponse> CriarPagamentoPixAsync(
        CriarPagamentoPixRequest request,
        CancellationToken cancellationToken = default)
    {
        var paymentRequest = new PaymentCreateRequest
        {
            TransactionAmount = request.Valor,
            Description = request.Descricao,
            PaymentMethodId = MetodoPix,
            ExternalReference = request.ReferenciaExterna,
            NotificationUrl = string.IsNullOrWhiteSpace(_settings.NotificationUrl)
                ? null
                : _settings.NotificationUrl,
            DateOfExpiration = DateTime.UtcNow.AddMinutes(_settings.MinutosParaExpirarPix),
            Payer = new PaymentPayerRequest
            {
                Email = request.Pagador.Email,
                FirstName = request.Pagador.Nome,
                LastName = request.Pagador.Sobrenome,
                Identification = new IdentificationRequest
                {
                    Type = "CPF",
                    Number = request.Pagador.Cpf
                }
            }
        };

        // evita cobranca duplicada se o cliente reenviar a requisicao
        var requestOptions = new RequestOptions();
        requestOptions.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, Guid.NewGuid().ToString());

        var pagamento = await _paymentClient.CreateAsync(
            paymentRequest,
            requestOptions,
            cancellationToken);

        _logger.LogInformation(
            "PIX criado. Id: {PagamentoId} | Status: {Status}",
            pagamento.Id,
            pagamento.Status);

        return Mapear(pagamento);
    }

    public async Task<PagamentoResponse?> ConsultarPagamentoAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var pagamento = await _paymentClient.GetAsync(
                id,
                cancellationToken: cancellationToken);

            return Mapear(pagamento);
        }
        catch (MercadoPagoApiException ex) when (ex.StatusCode == StatusCodes.Status404NotFound)
        {
            _logger.LogWarning("Pagamento {PagamentoId} nao encontrado.", id);
            return null;
        }
    }

    private static PagamentoResponse Mapear(Payment pagamento)
    {
        var transacao = pagamento.PointOfInteraction?.TransactionData;

        return new PagamentoResponse
        {
            Id = pagamento.Id ?? 0,
            Status = pagamento.Status ?? "unknown",
            DetalheStatus = pagamento.StatusDetail,
            Valor = pagamento.TransactionAmount ?? 0,
            Descricao = pagamento.Description,
            ReferenciaExterna = pagamento.ExternalReference,
            QrCode = transacao?.QrCode,
            QrCodeBase64 = transacao?.QrCodeBase64,
            LinkComprovante = transacao?.TicketUrl,
            CriadoEm = pagamento.DateCreated,
            ExpiraEm = pagamento.DateOfExpiration
        };
    }
}
