namespace Korp.Faturamento.Models;

public class NotaItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProdutoId { get; set; }
    public string CodigoProduto { get; set; } = string.Empty;
    public string DescricaoProduto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
}

public class NotaFiscal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Numeracao { get; set; } = string.Empty;
    public string Status { get; set; } = "Aberta";
    public List<NotaItem> Itens { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool Impresso { get; set; } = false;
}