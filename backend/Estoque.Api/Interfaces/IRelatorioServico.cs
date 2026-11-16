using Estoque.Api.Modelos.Dtos;

namespace Estoque.Api.Interfaces;

public interface IRelatorioServico
{
    Task<RelatorioEstoqueDto> GerarRelatorioEstoqueAsync();
}
