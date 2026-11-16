namespace Estoque.Validacao.Testes;

public class ValidadorProdutoTestes
{
    // ---------- ValidarNome ----------

    [Theory]
    [InlineData("Mouse", true)]
    [InlineData("USB", true)]
    [InlineData("  Teclado  ", true)]
    [InlineData("ab", false)]
    [InlineData("  a  ", false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    public void ValidarNome_DeveRetornarEsperado(string? nome, bool esperado)
    {
        // Arrange (os dados chegam pelos parâmetros)

        // Act
        var resultado = ValidadorProduto.ValidarNome(nome);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void ValidarNome_ComExatamente100Caracteres_DeveRetornarTrue()
    {
        // Arrange
        var nome = new string('A', 100);

        // Act
        var resultado = ValidadorProduto.ValidarNome(nome);

        // Assert
        Assert.True(resultado);
    }

    [Fact]
    public void ValidarNome_ComMaisDe100Caracteres_DeveRetornarFalse()
    {
        // Arrange
        var nome = new string('A', 101);

        // Act
        var resultado = ValidadorProduto.ValidarNome(nome);

        // Assert
        Assert.False(resultado);
    }

    // ---------- ValidarPreco ----------
    // Atenção: decimal não pode ser usado em [InlineData]; por isso o parâmetro é double.

    [Theory]
    [InlineData(0.01, true)]
    [InlineData(10.5, true)]
    [InlineData(1000000, true)]
    [InlineData(0, false)]
    [InlineData(-5, false)]
    [InlineData(1000000.01, false)]
    public void ValidarPreco_DeveRetornarEsperado(double preco, bool esperado)
    {
        // Arrange
        var valor = (decimal)preco;

        // Act
        var resultado = ValidadorProduto.ValidarPreco(valor);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void ValidarPreco_Zero_DeveRetornarFalse()
    {
        // Arrange
        var preco = 0m;

        // Act
        var resultado = ValidadorProduto.ValidarPreco(preco);

        // Assert
        Assert.False(resultado);
    }

    // ---------- ValidarQuantidade ----------

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(1000000, true)]
    [InlineData(-1, false)]
    [InlineData(1000001, false)]
    public void ValidarQuantidade_DeveRetornarEsperado(int quantidade, bool esperado)
    {
        // Arrange

        // Act
        var resultado = ValidadorProduto.ValidarQuantidade(quantidade);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void ValidarQuantidade_Zero_DeveSerPermitida()
    {
        // Arrange
        var quantidade = 0;

        // Act
        var resultado = ValidadorProduto.ValidarQuantidade(quantidade);

        // Assert
        Assert.True(resultado);
    }

    [Fact]
    public void ValidarQuantidade_Negativa_DeveSerRejeitada()
    {
        // Arrange
        var quantidade = -10;

        // Act
        var resultado = ValidadorProduto.ValidarQuantidade(quantidade);

        // Assert
        Assert.False(resultado);
    }
}
