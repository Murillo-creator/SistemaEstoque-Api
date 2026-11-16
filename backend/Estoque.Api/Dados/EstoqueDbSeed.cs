using Estoque.Api.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Api.Dados;

/// <summary>
/// Carga inicial de categorias e produtos. Pode rodar quantas vezes quiser:
/// só insere o que ainda não existe (compara pelo nome), então nunca duplica registros.
/// </summary>
public static class EstoqueDbSeed
{
    public static async Task SemearAsync(EstoqueDbContext contexto)
    {
        var categorias = new[]
        {
            new Categoria { Nome = "Periféricos", Descricao = "Mouses, teclados e headsets" },
            new Categoria { Nome = "Informática", Descricao = "Computadores, monitores e armazenamento" },
            new Categoria { Nome = "Escritório", Descricao = "Papelaria e material de escritório" }
        };

        foreach (var categoria in categorias)
        {
            if (!await contexto.Categorias.AnyAsync(c => c.Nome == categoria.Nome))
                contexto.Categorias.Add(categoria);
        }

        await contexto.SaveChangesAsync();

        var produtos = new (string Nome, decimal Preco, int Quantidade, string Categoria)[]
        {
            ("Mouse sem fio", 59.90m, 30, "Periféricos"),
            ("Teclado mecânico", 249.90m, 15, "Periféricos"),
            ("Headset gamer", 189.90m, 3, "Periféricos"),
            ("Notebook 15 polegadas", 3499.00m, 8, "Informática"),
            ("Monitor 24 polegadas", 899.00m, 4, "Informática"),
            ("SSD 480GB", 229.90m, 25, "Informática"),
            ("Papel A4 resma 500 folhas", 27.50m, 80, "Escritório"),
            ("Caneta esferográfica azul", 1.80m, 2, "Escritório")
        };

        foreach (var (nome, preco, quantidade, nomeCategoria) in produtos)
        {
            if (await contexto.Produtos.AnyAsync(p => p.Nome == nome))
                continue;

            var categoria = await contexto.Categorias.FirstAsync(c => c.Nome == nomeCategoria);

            contexto.Produtos.Add(new Produto
            {
                Nome = nome,
                Preco = preco,
                QuantidadeEstoque = quantidade,
                CategoriaId = categoria.Id
            });
        }

        await contexto.SaveChangesAsync();
    }
}
