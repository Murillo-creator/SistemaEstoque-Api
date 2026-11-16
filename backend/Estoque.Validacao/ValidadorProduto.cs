namespace Estoque.Validacao;

/// <summary>
/// Regras de validação do Produto (disponível desde a versão 1.0.0).
/// Não conhece ASP.NET Core nem EF Core: recebe valores simples e devolve bool.
/// </summary>
public static class ValidadorProduto
{
    /// <summary>Nome obrigatório, de 3 a 100 caracteres (ignorando espaços nas pontas).</summary>
    public static bool ValidarNome(string? nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return false;

        var tamanho = nome.Trim().Length;
        return tamanho >= 3 && tamanho <= 100;
    }

    /// <summary>Preço maior que zero e até 1.000.000.</summary>
    public static bool ValidarPreco(decimal preco)
    {
        return preco > 0 && preco <= 1_000_000m;
    }

    /// <summary>Quantidade em estoque de 0 a 1.000.000 (zero é permitido, negativo não).</summary>
    public static bool ValidarQuantidade(int quantidade)
    {
        return quantidade >= 0 && quantidade <= 1_000_000;
    }
}
