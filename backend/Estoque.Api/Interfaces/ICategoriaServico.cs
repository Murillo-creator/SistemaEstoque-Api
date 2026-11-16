using Estoque.Api.Modelos;
using Estoque.Api.Modelos.Enum;

namespace Estoque.Api.Interfaces;

public interface ICategoriaServico
{
    Task<List<Categoria>> ListarAsync();
    Task<Categoria?> BuscarPorIdAsync(int id);
    Task<(Categoria? categoria, List<string> erros)> CadastrarAsync(Categoria categoria);
    Task<(Categoria? categoria, bool encontrado, List<string> erros)> AtualizarAsync(int id, Categoria categoria);
    Task<ResultadoRemocao> RemoverAsync(int id);
}
