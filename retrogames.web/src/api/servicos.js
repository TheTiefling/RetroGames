import api from './api'

export const autenticacaoApi = {
  async entrar(credenciais) { return (await api.post('/Autenticacao/login', credenciais)).data.data },
  async cadastrar(dados) { return (await api.post('/Autenticacao/cadastrar', dados)).data.data },
  async sair() { return (await api.post('/Autenticacao/logout')).data },
  async usuarioAtual() { return (await api.get('/Autenticacao/eu')).data.data }
}
export const jogoApi = {
  async listar(parametros = {}) { return (await api.get('/Jogo', { params: parametros })).data.data },
  async buscarPorId(id) { return (await api.get(`/Jogo/${id}`)).data.data },
  async inserir(jogo) { return (await api.post('/Jogo', jogo)).data.data },
  async alterar(id, jogo) { return (await api.put(`/Jogo/${id}`, jogo)).data.data },
  async desativar(id) { return (await api.delete(`/Jogo/${id}`)).data },
  async ativar(id) { return (await api.put(`/Jogo/${id}/ativar`)).data },
  async excluir(id) { return (await api.delete(`/Jogo/${id}/excluir`)).data }
}
export const plataformaApi = {
  async listar() { return (await api.get('/Plataforma')).data.data },
  async buscarPorId(id) { return (await api.get(`/Plataforma/${id}`)).data.data },
  async inserir(plataforma) { return (await api.post('/Plataforma', plataforma)).data.data },
  async alterar(id, plataforma) { return (await api.put(`/Plataforma/${id}`, plataforma)).data.data },
  async excluir(id) { return (await api.delete(`/Plataforma/${id}`)).data }
}
export const generoApi = {
  async listar() { return (await api.get('/Genero')).data.data },
  async buscarPorId(id) { return (await api.get(`/Genero/${id}`)).data.data },
  async inserir(genero) { return (await api.post('/Genero', genero)).data.data },
  async alterar(id, genero) { return (await api.put(`/Genero/${id}`, genero)).data.data },
  async excluir(id) { return (await api.delete(`/Genero/${id}`)).data }
}
export const condicaoJogoApi = { async listar() { return (await api.get('/CondicaoJogo')).data.data } }
export const situacaoPedidoApi = { async listar() { return (await api.get('/SituacaoPedido')).data.data } }
export const pedidoApi = {
  async finalizar(pedido) { return (await api.post('/Pedido', pedido)).data.data },
  async meus() { return (await api.get('/Pedido/meus')).data.data },
  async buscarPorId(id) { return (await api.get(`/Pedido/${id}`)).data.data },
  async listarTodos(idSituacao) { return (await api.get('/Pedido', { params: idSituacao ? { idSituacao } : {} })).data.data },
  async alterarSituacao(id, idSituacao) { return (await api.put(`/Pedido/${id}/situacao`, { idSituacao })).data }
}
