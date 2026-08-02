namespace ApiPagamentos.Api.Models.Responses;

public class ErroResponse
{
    public ErroResponse(string mensagem, IEnumerable<string>? detalhes = null)
    {
        Mensagem = mensagem;
        Detalhes = detalhes?.ToList() ?? new List<string>();
    }

    public string Mensagem { get; set; }

    public List<string> Detalhes { get; set; }
}
