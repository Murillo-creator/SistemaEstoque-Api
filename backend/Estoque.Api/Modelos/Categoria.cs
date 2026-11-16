using System.Text.Json.Serialization;

namespace Estoque.Api.Modelos;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }

    // Relacionamento 1:N -> uma categoria possui vários produtos.
    // [JsonIgnore] evita o ciclo Categoria -> Produtos -> Categoria no JSON.
    [JsonIgnore]
    public List<Produto> Produtos { get; set; } = new();
}
