using Estoque.Api.Interfaces;
using Estoque.Api.Modelos.Dtos;
using Estoque.Validacao;

namespace Estoque.Api.Servicos;

public class ProdutoValidacaoServico : IProdutoValidacaoServico
{
    public List<string> Validar(ProdutoEntradaDto produto)
    {
        var erros = new List<string>();

        if (!ValidadorProduto.ValidarNome(produto.Nome))
            erros.Add("Nome do produto inválido, informe de 3 a 100 caracteres");

        if (!ValidadorProduto.ValidarPreco(produto.Preco))
            erros.Add("Preço inválido, informe um valor maior que zero e até 1.000.000");

        if (!ValidadorProduto.ValidarQuantidade(produto.QuantidadeEstoque))
            erros.Add("Quantidade em estoque inválida, informe um valor entre 0 e 1.000.000");

        return erros;
    }
}
