namespace Estoque.Validacao;

/// <summary>
/// Regras de validação da Categoria (novidade da versão 1.1.0 - mudança MINOR do SemVer).
/// </summary>
public static class ValidadorCategoria
{
    /// <summary>Nome obrigatório, de 3 a 50 caracteres.</summary>
    public static bool ValidarNome(string? nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return false;

        var tamanho = nome.Trim().Length;
        return tamanho >= 3 && tamanho <= 50;
    }

    /// <summary>Descrição é opcional; quando informada, no máximo 200 caracteres.</summary>
    public static bool ValidarDescricao(string? descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            return true;

        return descricao.Trim().Length <= 200;
    }
}
