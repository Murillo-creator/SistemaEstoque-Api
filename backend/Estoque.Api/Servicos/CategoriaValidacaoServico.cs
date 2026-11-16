using Estoque.Api.Interfaces;
using Estoque.Api.Modelos;
using Estoque.Validacao;

namespace Estoque.Api.Servicos;

public class CategoriaValidacaoServico : ICategoriaValidacaoServico
{
    public List<string> Validar(Categoria categoria)
    {
        var erros = new List<string>();

        if (!ValidadorCategoria.ValidarNome(categoria.Nome))
            erros.Add("Nome da categoria inválido, informe de 3 a 50 caracteres");

        if (!ValidadorCategoria.ValidarDescricao(categoria.Descricao))
            erros.Add("Descrição inválida, informe no máximo 200 caracteres");

        return erros;
    }
}
