using Estoque.Api.Modelos;

namespace Estoque.Api.Interfaces;

public interface ICategoriaRepositorio
{
    Task<List<Categoria>> ListarAsync();
    Task<Categoria?> BuscarPorIdAsync(int id);
    Task<Categoria?> BuscarPorNomeAsync(string nome);
    Task<bool> PossuiProdutosAsync(int id);
    Task AdicionarAsync(Categoria categoria);
    void Remover(Categoria categoria);
    Task SalvarAsync();
}
