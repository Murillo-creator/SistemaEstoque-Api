import { HttpErrorResponse } from '@angular/common/http';
import { extrairMensagens } from './erros';

describe('extrairMensagens', () => {
  it('devolve a lista de mensagens de um 400 da biblioteca de validação', () => {
    const erro = new HttpErrorResponse({ status: 400, error: ['Nome inválido', 'Preço inválido'] });

    expect(extrairMensagens(erro)).toEqual(['Nome inválido', 'Preço inválido']);
  });

  it('devolve a mensagem de um 404 enviada pela API', () => {
    const erro = new HttpErrorResponse({ status: 404, error: ['Produto não encontrado'] });

    expect(extrairMensagens(erro)).toEqual(['Produto não encontrado']);
  });

  it('avisa quando a API está fora do ar', () => {
    const erro = new HttpErrorResponse({ status: 0 });

    expect(extrairMensagens(erro)[0]).toContain('conectar');
  });
});
