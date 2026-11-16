using Estoque.Api.Modelos;

namespace Estoque.Api.Interfaces;

public interface IProdutoRepositorio
{
    Task<List<Produto>> ListarAsync(int? categoriaId);
    Task<Produto?> BuscarPorIdAsync(int id);
    Task AdicionarAsync(Produto produto);
    void Remover(Produto produto);
    Task SalvarAsync();
}
