using Estoque.Api.Dados;
using Estoque.Api.Interfaces;
using Estoque.Api.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Api.Repositorios;

public class CategoriaRepositorio : ICategoriaRepositorio
{
    private readonly EstoqueDbContext _contexto;

    public CategoriaRepositorio(EstoqueDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task AdicionarAsync(Categoria categoria)
    {
        await _contexto.Categorias.AddAsync(categoria);
    }

    public async Task<Categoria?> BuscarPorIdAsync(int id)
    {
        return await _contexto.Categorias.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Categoria?> BuscarPorNomeAsync(string nome)
    {
        var nomeMinusculo = nome.ToLower();
        return await _contexto.Categorias.FirstOrDefaultAsync(c => c.Nome.ToLower() == nomeMinusculo);
    }

    public async Task<List<Categoria>> ListarAsync()
    {
        return await _contexto.Categorias.OrderBy(c => c.Nome).ToListAsync();
    }

    public async Task<bool> PossuiProdutosAsync(int id)
    {
        return await _contexto.Produtos.AnyAsync(p => p.CategoriaId == id);
    }

    public void Remover(Categoria categoria)
    {
        _contexto.Categorias.Remove(categoria);
    }

    public async Task SalvarAsync()
    {
        await _contexto.SaveChangesAsync();
    }
}
