using Estoque.Api.Interfaces;
using Estoque.Api.Modelos.Dtos;

namespace Estoque.Api.Servicos;

/// <summary>
/// Não há tabela de usuários: o único usuário é o "UsuarioPadrao" do appsettings.json.
/// </summary>
public class AutenticacaoServico : IAutenticacaoServico
{
    private readonly IConfiguration _configuration;

    public AutenticacaoServico(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public bool ValidarCredenciais(LoginRequisicao credenciais)
    {
        var loginPadrao = _configuration["UsuarioPadrao:Login"];
        var senhaPadrao = _configuration["UsuarioPadrao:Senha"];

        if (string.IsNullOrWhiteSpace(loginPadrao) || string.IsNullOrWhiteSpace(senhaPadrao))
            return false;

        return credenciais.Login == loginPadrao && credenciais.Senha == senhaPadrao;
    }
}
