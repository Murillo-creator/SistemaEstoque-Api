namespace Estoque.Api.Modelos.Dtos;

// Dados que a API devolve para o produto (inclui o nome da categoria)
public class ProdutoRespostaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
    public int CategoriaId { get; set; }
    public string CategoriaNome { get; set; } = string.Empty;

    public static ProdutoRespostaDto DeProduto(Produto produto)
    {
        return new ProdutoRespostaDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Preco = produto.Preco,
            QuantidadeEstoque = produto.QuantidadeEstoque,
            CategoriaId = produto.CategoriaId,
            CategoriaNome = produto.Categoria?.Nome ?? string.Empty
        };
    }
}
