namespace ApiPagamentos.Api.Configuration;

public class MercadoPagoSettings
{
    public const string SectionName = "MercadoPago";

    public string AccessToken { get; set; } = string.Empty;

    /// <summary>URL do webhook. Ainda nao implementado.</summary>
    public string? NotificationUrl { get; set; }

    public int MinutosParaExpirarPix { get; set; } = 30;
}
