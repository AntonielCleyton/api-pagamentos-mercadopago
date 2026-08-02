using ApiPagamentos.Api.Models.Requests;
using ApiPagamentos.Api.Models.Responses;
using ApiPagamentos.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiPagamentos.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class PagamentosController : ControllerBase
{
    private readonly IPagamentoService _pagamentoService;
    private readonly ILogger<PagamentosController> _logger;

    public PagamentosController(
        IPagamentoService pagamentoService,
        ILogger<PagamentosController> logger)
    {
        _pagamentoService = pagamentoService;
        _logger = logger;
    }

    /// <summary>Cria uma cobrança PIX e retorna o QR Code para pagamento.</summary>
    /// <response code="201">Cobrança criada com sucesso.</response>
    /// <response code="400">Dados inválidos ou recusados pelo Mercado Pago.</response>
    /// <response code="502">Falha na comunicação com o Mercado Pago.</response>
    [HttpPost("pix")]
    [ProducesResponseType(typeof(PagamentoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> CriarPix(
        [FromBody] CriarPagamentoPixRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Solicitacao de PIX no valor de {Valor}.", request.Valor);

        var pagamento = await _pagamentoService.CriarPagamentoPixAsync(request, cancellationToken);

        return CreatedAtAction(nameof(ConsultarPorId), new { id = pagamento.Id }, pagamento);
    }

    /// <summary>Consulta o status de um pagamento.</summary>
    /// <param name="id">Id do pagamento no Mercado Pago.</param>
    /// <response code="200">Pagamento encontrado.</response>
    /// <response code="404">Pagamento não encontrado.</response>
    /// <response code="502">Falha na comunicação com o Mercado Pago.</response>
    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(PagamentoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> ConsultarPorId(long id, CancellationToken cancellationToken)
    {
        var pagamento = await _pagamentoService.ConsultarPagamentoAsync(id, cancellationToken);

        if (pagamento is null)
        {
            return NotFound(new ErroResponse($"Pagamento {id} não encontrado."));
        }

        return Ok(pagamento);
    }
}
