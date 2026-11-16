// Resposta da API (ProdutoRespostaDto)
export interface Produto {
  id: number;
  nome: string;
  preco: number;
  quantidadeEstoque: number;
  categoriaId: number;
  categoriaNome: string;
}

// Envio para a API (ProdutoEntradaDto)
export interface ProdutoEntrada {
  nome: string;
  preco: number;
  quantidadeEstoque: number;
  categoriaId: number;
}
