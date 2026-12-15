export function obterMensagemErro(erro, padrao = 'Não foi possível concluir a operação.') {
  return erro?.response?.data?.errorMessage || erro?.message || padrao
}

export function obterErrosDosCampos(erro) {
  const resposta = erro?.response?.data
  if (resposta?.responseCode !== 3 || !resposta.data || typeof resposta.data !== 'object') return {}
  return Object.fromEntries(Object.entries(resposta.data).map(([campo, mensagens]) => [campo.charAt(0).toLowerCase() + campo.slice(1), Array.isArray(mensagens) ? mensagens[0] : String(mensagens)]))
}
