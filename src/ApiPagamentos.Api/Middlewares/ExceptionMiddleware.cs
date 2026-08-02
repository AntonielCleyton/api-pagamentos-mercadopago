using System.Text.Json;
using ApiPagamentos.Api.Models.Responses;
using MercadoPago.Error;

namespace ApiPagamentos.Api.Middlewares;

public class ExceptionMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (MercadoPagoApiException ex)
        {
            _logger.LogError(ex, "Erro retornado pela API do Mercado Pago.");

            // 4xx = problema no que enviamos, 5xx = gateway indisponivel
            var statusCode = ex.StatusCode is >= 400 and < 500
                ? StatusCodes.Status400BadRequest
                : StatusCodes.Status502BadGateway;

            var detalhes = ex.ApiError?.Message is null
                ? Array.Empty<string>()
                : new[] { ex.ApiError.Message };

            await EscreverAsync(
                context,
                statusCode,
                new ErroResponse("Não foi possível processar o pagamento no Mercado Pago.", detalhes));
        }
        catch (MercadoPagoException ex)
        {
            _logger.LogError(ex, "Falha de comunicacao com o Mercado Pago.");

            await EscreverAsync(
                context,
                StatusCodes.Status502BadGateway,
                new ErroResponse("Falha de comunicação com o Mercado Pago. Tente novamente."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado.");

            await EscreverAsync(
                context,
                StatusCodes.Status500InternalServerError,
                new ErroResponse("Erro interno no servidor."));
        }
    }

    private static async Task EscreverAsync(HttpContext context, int statusCode, ErroResponse erro)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        await context.Response.WriteAsync(JsonSerializer.Serialize(erro, JsonOptions));
    }
}
