import axios from 'axios'

const api = axios.create({ baseURL: '/api', withCredentials: true })

api.interceptors.response.use(
  resposta => resposta,
  erro => {
    const rota = String(erro.config?.url || '')
    const rotaPublica = /\/Autenticacao\/(login|cadastrar|cadastro)$/i.test(rota)
    if (erro.response?.status === 401 && !rotaPublica && typeof window !== 'undefined')
      window.dispatchEvent(new Event('sessao:expirada'))
    return Promise.reject(erro)
  }
)

export default api