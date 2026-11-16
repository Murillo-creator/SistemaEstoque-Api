import { HttpErrorResponse } from '@angular/common/http';

// Converte qualquer erro HTTP da API em uma lista de mensagens para mostrar na tela.
// Formatos tratados:
//   400 / 404 -> ["mensagem 1", "mensagem 2"]           (validação, regra de negócio, JSON inválido, id inexistente)
//   401       -> { mensagem: "..." }                    (login inválido)
//   outros    -> { errors: { campo: ["..."] } }, { title } (formatos padrão do ASP.NET, por segurança)
export function extrairMensagens(erro: unknown): string[] {
  if (!(erro instanceof HttpErrorResponse)) {
    return ['Ocorreu um erro inesperado.'];
  }

  if (erro.status === 0) {
    return ['Não foi possível conectar à API. Verifique se ela está em execução.'];
  }

  if (erro.status === 401) {
    return ['Sessão expirada ou usuário não autenticado. Faça login novamente.'];
  }

  const corpo = erro.error;

  if (Array.isArray(corpo)) {
    return corpo.map((mensagem) => String(mensagem));
  }

  if (erro.status === 404) {
    return ['Registro não encontrado.'];
  }

  if (corpo && typeof corpo === 'object') {
    if (corpo.errors && typeof corpo.errors === 'object') {
      const mensagens = (Object.values(corpo.errors) as string[][]).flat();

      if (mensagens.length > 0) {
        return mensagens;
      }
    }

    if (typeof corpo.mensagem === 'string') {
      return [corpo.mensagem];
    }

    if (typeof corpo.title === 'string') {
      return [corpo.title];
    }
  }

  return [`Erro ${erro.status} ao comunicar com a API.`];
}
