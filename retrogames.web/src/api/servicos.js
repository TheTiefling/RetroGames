import api from './api'

export const jogoApi = {
  async listar(parametros = {}) { const resposta = await api.get('/Jogo', { params: parametros }); return resposta.data.data },
  async buscarPorId(id) { const resposta = await api.get(`/Jogo/${id}`); return resposta.data.data }
}

export const plataformaApi = { async listar() { const resposta = await api.get('/Plataforma'); return resposta.data.data } }
export const generoApi = { async listar() { const resposta = await api.get('/Genero'); return resposta.data.data } }
export const condicaoJogoApi = { async listar() { const resposta = await api.get('/CondicaoJogo'); return resposta.data.data } }
export const pedidoApi = {
  async finalizar(pedido) { const resposta = await api.post('/Pedido', pedido); return resposta.data.data },
  async meus() { const resposta = await api.get('/Pedido/meus'); return resposta.data.data }
}