using Estoque.Api.Interfaces;
using Estoque.Api.Modelos.Dtos;

namespace Estoque.Api.Servicos;

public class RelatorioServico : IRelatorioServico
{
    private const int LimiteEstoqueBaixoPadrao = 5;

    private readonly IProdutoRepositorio _produtoRepositorio;
    private readonly IConfiguration _configuration;

    public RelatorioServico(IProdutoRepositorio produtoRepositorio, IConfiguration configuration)
    {
        _produtoRepositorio = produtoRepositorio;
        _configuration = configuration;
    }

    /// <summary>
    /// Regras do cálculo:
    ///  - TotalProdutos        = quantidade de produtos cadastrados
    ///  - TotalItensEmEstoque  = soma de QuantidadeEstoque de todos os produtos
    ///  - ValorTotalEstoque    = soma de (Preco x QuantidadeEstoque) de todos os produtos
    ///  - ProdutosEstoqueBaixo = produtos com QuantidadeEstoque menor ou igual a Estoque:LimiteEstoqueBaixo (appsettings.json, padrão 5)
    /// </summary>
    public async Task<RelatorioEstoqueDto> GerarRelatorioEstoqueAsync()
    {
        var limite = int.TryParse(_configuration["Estoque:LimiteEstoqueBaixo"], out var valor)
            ? valor
            : LimiteEstoqueBaixoPadrao;

        var produtos = await _produtoRepositorio.ListarAsync(null);

        // Os cálculos são feitos em memória (o SQLite não soma decimal direto no banco)
        return new RelatorioEstoqueDto
        {
            TotalProdutos = produtos.Count,
            TotalItensEmEstoque = produtos.Sum(p => (long)p.QuantidadeEstoque),
            ValorTotalEstoque = produtos.Sum(p => p.Preco * p.QuantidadeEstoque),
            LimiteEstoqueBaixo = limite,
            ProdutosEstoqueBaixo = produtos
                .Where(p => p.QuantidadeEstoque <= limite)
                .Select(ProdutoRespostaDto.DeProduto)
                .ToList()
        };
    }
}
