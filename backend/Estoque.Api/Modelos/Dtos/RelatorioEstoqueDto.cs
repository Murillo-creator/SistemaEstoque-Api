namespace Estoque.Api.Modelos.Dtos;

// Resultado de GET /api/relatorio/estoque (não é tabela do banco)
public class RelatorioEstoqueDto
{
    public int TotalProdutos { get; set; }
    public long TotalItensEmEstoque { get; set; }
    public decimal ValorTotalEstoque { get; set; }
    public int LimiteEstoqueBaixo { get; set; }
    public List<ProdutoRespostaDto> ProdutosEstoqueBaixo { get; set; } = new();
}
