using Estoque.Api.Interfaces;
using Estoque.Api.Modelos;
using Estoque.Api.Modelos.Dtos;

namespace Estoque.Api.Servicos;

public class ProdutoServico : IProdutoServico
{
    private readonly IProdutoRepositorio _repositorio;
    private readonly ICategoriaRepositorio _categoriaRepositorio;
    private readonly IProdutoValidacaoServico _validacaoServico;

    public ProdutoServico(
        IProdutoRepositorio repositorio,
        ICategoriaRepositorio categoriaRepositorio,
        IProdutoValidacaoServico validacaoServico)
    {
        _repositorio = repositorio;
        _categoriaRepositorio = categoriaRepositorio;
        _validacaoServico = validacaoServico;
    }

    public async Task<List<ProdutoRespostaDto>> ListarAsync(int? categoriaId)
    {
        var produtos = await _repositorio.ListarAsync(categoriaId);
        return produtos.Select(ProdutoRespostaDto.DeProduto).ToList();
    }

    public async Task<ProdutoRespostaDto?> BuscarPorIdAsync(int id)
    {
        var produto = await _repositorio.BuscarPorIdAsync(id);
        return produto is null ? null : ProdutoRespostaDto.DeProduto(produto);
    }

    public async Task<(ProdutoRespostaDto? produto, List<string> erros)> CadastrarAsync(ProdutoEntradaDto dto)
    {
        var erros = _validacaoServico.Validar(dto);

        if (erros.Count > 0)
            return (null, erros);

        // Regra de negócio: a categoria informada precisa existir
        var categoria = await _categoriaRepositorio.BuscarPorIdAsync(dto.CategoriaId);

        if (categoria is null)
        {
            erros.Add("Categoria informada não existe");
            return (null, erros);
        }

        var produto = new Produto
        {
            Nome = dto.Nome.Trim(),
            Preco = dto.Preco,
            QuantidadeEstoque = dto.QuantidadeEstoque,
            CategoriaId = categoria.Id,
            Categoria = categoria
        };

        await _repositorio.AdicionarAsync(produto);
        await _repositorio.SalvarAsync();
        return (ProdutoRespostaDto.DeProduto(produto), erros);
    }

    public async Task<(ProdutoRespostaDto? produto, bool encontrado, List<string> erros)> AtualizarAsync(int id, ProdutoEntradaDto dto)
    {
        var erros = _validacaoServico.Validar(dto);

        if (erros.Count > 0)
            return (null, false, erros);

        var existente = await _repositorio.BuscarPorIdAsync(id);

        if (existente is null)
            return (null, false, erros);

        var categoria = await _categoriaRepositorio.BuscarPorIdAsync(dto.CategoriaId);

        if (categoria is null)
        {
            erros.Add("Categoria informada não existe");
            return (null, true, erros);
        }

        existente.Nome = dto.Nome.Trim();
        existente.Preco = dto.Preco;
        existente.QuantidadeEstoque = dto.QuantidadeEstoque;
        existente.CategoriaId = categoria.Id;
        existente.Categoria = categoria;

        await _repositorio.SalvarAsync();
        return (ProdutoRespostaDto.DeProduto(existente), true, erros);
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var existente = await _repositorio.BuscarPorIdAsync(id);

        if (existente is null)
            return false;

        _repositorio.Remover(existente);
        await _repositorio.SalvarAsync();
        return true;
    }
}
