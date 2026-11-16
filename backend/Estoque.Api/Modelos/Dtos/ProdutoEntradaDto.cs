namespace Estoque.Api.Modelos.Dtos;

// Dados que o cliente envia no POST e no PUT de produto
public class ProdutoEntradaDto
{
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
    public int CategoriaId { get; set; }
}
