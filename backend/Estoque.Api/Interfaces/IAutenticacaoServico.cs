using Estoque.Api.Modelos.Dtos;

namespace Estoque.Api.Interfaces;

public interface IAutenticacaoServico
{
    bool ValidarCredenciais(LoginRequisicao credenciais);
}
