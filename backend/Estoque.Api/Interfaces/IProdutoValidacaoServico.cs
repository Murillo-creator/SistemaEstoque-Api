using Estoque.Api.Modelos.Dtos;

namespace Estoque.Api.Interfaces;

public interface IProdutoValidacaoServico
{
    List<string> Validar(ProdutoEntradaDto produto);
}
