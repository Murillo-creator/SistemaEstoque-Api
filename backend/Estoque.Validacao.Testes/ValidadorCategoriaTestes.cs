namespace Estoque.Validacao.Testes;

public class ValidadorCategoriaTestes
{
    [Theory]
    [InlineData("Periféricos", true)]
    [InlineData("  Papelaria  ", true)]
    [InlineData("TI", false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    public void ValidarNome_DeveRetornarEsperado(string? nome, bool esperado)
    {
        // Arrange

        // Act
        var resultado = ValidadorCategoria.ValidarNome(nome);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void ValidarNome_Com50Caracteres_DeveRetornarTrue()
    {
        // Arrange
        var nome = new string('B', 50);

        // Act
        var resultado = ValidadorCategoria.ValidarNome(nome);

        // Assert
        Assert.True(resultado);
    }

    [Fact]
    public void ValidarNome_ComMaisDe50Caracteres_DeveRetornarFalse()
    {
        // Arrange
        var nome = new string('B', 51);

        // Act
        var resultado = ValidadorCategoria.ValidarNome(nome);

        // Assert
        Assert.False(resultado);
    }

    [Fact]
    public void ValidarDescricao_Nula_DeveRetornarTrue()
    {
        // Arrange
        string? descricao = null;

        // Act
        var resultado = ValidadorCategoria.ValidarDescricao(descricao);

        // Assert
        Assert.True(resultado);
    }

    [Fact]
    public void ValidarDescricao_Com200Caracteres_DeveRetornarTrue()
    {
        // Arrange
        var descricao = new string('D', 200);

        // Act
        var resultado = ValidadorCategoria.ValidarDescricao(descricao);

        // Assert
        Assert.True(resultado);
    }

    [Fact]
    public void ValidarDescricao_ComMaisDe200Caracteres_DeveRetornarFalse()
    {
        // Arrange
        var descricao = new string('D', 201);

        // Act
        var resultado = ValidadorCategoria.ValidarDescricao(descricao);

        // Assert
        Assert.False(resultado);
    }
}
