using Estoque.Api.Modelos;

namespace Estoque.Api.Interfaces;

public interface ICategoriaValidacaoServico
{
    List<string> Validar(Categoria categoria);
}
