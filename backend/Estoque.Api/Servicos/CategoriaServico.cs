using Estoque.Api.Interfaces;
using Estoque.Api.Modelos;
using Estoque.Api.Modelos.Enum;

namespace Estoque.Api.Servicos;

public class CategoriaServico : ICategoriaServico
{
    private readonly ICategoriaRepositorio _repositorio;
    private readonly ICategoriaValidacaoServico _validacaoServico;

    public CategoriaServico(ICategoriaRepositorio repositorio, ICategoriaValidacaoServico validacaoServico)
    {
        _repositorio = repositorio;
        _validacaoServico = validacaoServico;
    }

    public async Task<List<Categoria>> ListarAsync()
    {
        return await _repositorio.ListarAsync();
    }

    public async Task<Categoria?> BuscarPorIdAsync(int id)
    {
        return await _repositorio.BuscarPorIdAsync(id);
    }

    public async Task<(Categoria? categoria, List<string> erros)> CadastrarAsync(Categoria categoria)
    {
        var erros = _validacaoServico.Validar(categoria);

        if (erros.Count > 0)
            return (null, erros);

        // O corpo da requisição é a própria entidade: ajustamos o que veio do cliente
        categoria.Id = 0;
        categoria.Nome = categoria.Nome.Trim();
        categoria.Descricao = string.IsNullOrWhiteSpace(categoria.Descricao) ? null : categoria.Descricao.Trim();

        // Regra de negócio: não pode haver duas categorias com o mesmo nome
        if (await _repositorio.BuscarPorNomeAsync(categoria.Nome) is not null)
        {
            erros.Add($"Já existe uma categoria com o nome {categoria.Nome}");
            return (null, erros);
        }

        await _repositorio.AdicionarAsync(categoria);
        await _repositorio.SalvarAsync();
        return (categoria, erros);
    }

    public async Task<(Categoria? categoria, bool encontrado, List<string> erros)> AtualizarAsync(int id, Categoria categoria)
    {
        var erros = _validacaoServico.Validar(categoria);

        if (erros.Count > 0)
            return (null, false, erros);

        var existente = await _repositorio.BuscarPorIdAsync(id);

        if (existente is null)
            return (null, false, erros);

        var nome = categoria.Nome.Trim();
        var outraComMesmoNome = await _repositorio.BuscarPorNomeAsync(nome);

        if (outraComMesmoNome is not null && outraComMesmoNome.Id != id)
        {
            erros.Add($"Já existe uma categoria com o nome {nome}");
            return (null, true, erros);
        }

        existente.Nome = nome;
        existente.Descricao = string.IsNullOrWhiteSpace(categoria.Descricao) ? null : categoria.Descricao.Trim();

        await _repositorio.SalvarAsync();
        return (existente, true, erros);
    }

    public async Task<ResultadoRemocao> RemoverAsync(int id)
    {
        var existente = await _repositorio.BuscarPorIdAsync(id);

        if (existente is null)
            return ResultadoRemocao.NaoEncontrado;

        // Regra de negócio: categoria com produtos vinculados não pode ser excluída
        if (await _repositorio.PossuiProdutosAsync(id))
            return ResultadoRemocao.PossuiProdutos;

        _repositorio.Remover(existente);
        await _repositorio.SalvarAsync();
        return ResultadoRemocao.Removido;
    }
}
