export function obterMensagemErro(erro) {
  if (
    !erro.response ||
    erro.code === 'ECONNREFUSED' ||
    erro.code === 'ERR_NETWORK' ||
    erro.response.status >= 500
  ) {
    return 'Não foi possível conectar ao servidor.'
  }

  return erro.response.data?.errorMessage
    || 'Ocorreu um erro ao processar a solicitação.'
}
