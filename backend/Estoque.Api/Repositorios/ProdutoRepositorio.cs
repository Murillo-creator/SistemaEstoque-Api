using Estoque.Api.Dados;
using Estoque.Api.Interfaces;
using Estoque.Api.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Api.Repositorios;

public class ProdutoRepositorio : IProdutoRepositorio
{
    private readonly EstoqueDbContext _contexto;

    public ProdutoRepositorio(EstoqueDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task AdicionarAsync(Produto produto)
    {
        await _contexto.Produtos.AddAsync(produto);
    }

    public async Task<Produto?> BuscarPorIdAsync(int id)
    {
        return await _contexto.Produtos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Produto>> ListarAsync(int? categoriaId)
    {
        var consulta = _contexto.Produtos.Include(p => p.Categoria).AsQueryable();

        if (categoriaId.HasValue)
            consulta = consulta.Where(p => p.CategoriaId == categoriaId.Value);

        return await consulta.OrderBy(p => p.Nome).ToListAsync();
    }

    public void Remover(Produto produto)
    {
        _contexto.Produtos.Remove(produto);
    }

    public async Task SalvarAsync()
    {
        await _contexto.SaveChangesAsync();
    }
}
