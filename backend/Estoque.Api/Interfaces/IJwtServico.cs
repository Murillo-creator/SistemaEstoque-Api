namespace Estoque.Api.Interfaces;

public interface IJwtServico
{
    string GerarToken(string usuario);
}
