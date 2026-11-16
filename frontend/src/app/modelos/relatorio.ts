import { Produto } from './produto';

// Resposta de GET /api/relatorio/estoque (RelatorioEstoqueDto)
export interface RelatorioEstoque {
  totalProdutos: number;
  totalItensEmEstoque: number;
  valorTotalEstoque: number;
  limiteEstoqueBaixo: number;
  produtosEstoqueBaixo: Produto[];
}
