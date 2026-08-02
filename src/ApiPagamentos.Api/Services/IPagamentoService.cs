using ApiPagamentos.Api.Models.Requests;
using ApiPagamentos.Api.Models.Responses;

namespace ApiPagamentos.Api.Services;

public interface IPagamentoService
{
    Task<PagamentoResponse> CriarPagamentoPixAsync(
        CriarPagamentoPixRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Retorna null quando o pagamento nao existe.</summary>
    Task<PagamentoResponse?> ConsultarPagamentoAsync(
        long id,
        CancellationToken cancellationToken = default);
}
