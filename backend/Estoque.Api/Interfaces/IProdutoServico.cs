using Estoque.Api.Modelos.Dtos;

namespace Estoque.Api.Interfaces;

public interface IProdutoServico
{
    Task<List<ProdutoRespostaDto>> ListarAsync(int? categoriaId);
    Task<ProdutoRespostaDto?> BuscarPorIdAsync(int id);
    Task<(ProdutoRespostaDto? produto, List<string> erros)> CadastrarAsync(ProdutoEntradaDto produto);
    Task<(ProdutoRespostaDto? produto, bool encontrado, List<string> erros)> AtualizarAsync(int id, ProdutoEntradaDto produto);
    Task<bool> RemoverAsync(int id);
}
