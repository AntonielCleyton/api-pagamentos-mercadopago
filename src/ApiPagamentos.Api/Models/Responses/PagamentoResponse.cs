namespace ApiPagamentos.Api.Models.Responses;

public class PagamentoResponse
{
    public long Id { get; set; }

    /// <summary>pending, approved, rejected, cancelled ou refunded.</summary>
    public string Status { get; set; } = string.Empty;

    public string? DetalheStatus { get; set; }

    public decimal Valor { get; set; }

    public string? Descricao { get; set; }

    public string? ReferenciaExterna { get; set; }

    /// <summary>Codigo copia e cola.</summary>
    public string? QrCode { get; set; }

    /// <summary>Imagem do QR Code em base64.</summary>
    public string? QrCodeBase64 { get; set; }

    public string? LinkComprovante { get; set; }

    public DateTime? CriadoEm { get; set; }

    public DateTime? ExpiraEm { get; set; }
}
