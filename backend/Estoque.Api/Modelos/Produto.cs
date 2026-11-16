namespace Estoque.Api.Modelos;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }

    // Relacionamento 1:N -> cada produto pertence a uma categoria
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
}
