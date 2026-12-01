import { createContext, useContext, useEffect, useMemo, useState } from 'react'
import api from '../api/api'

const AutenticacaoContext = createContext(null)

export function AutenticacaoProvider({ children }) {
  const [usuario, setUsuario] = useState(null)
  const [carregando, setCarregando] = useState(true)

  useEffect(() => {
    let ativo = true
    const expirada = () => { if (ativo) setUsuario(null) }
    window.addEventListener('sessao:expirada', expirada)
    api.get('/Autenticacao/eu')
      .then(resposta => { if (ativo) setUsuario(resposta.data?.data ?? null) })
      .catch(() => { if (ativo) setUsuario(null) })
      .finally(() => { if (ativo) setCarregando(false) })
    return () => { ativo = false; window.removeEventListener('sessao:expirada', expirada) }
  }, [])

  async function entrar(credenciais) {
    const resposta = await api.post('/Autenticacao/login', credenciais)
    setUsuario(resposta.data.data)
    return resposta.data.data
  }

  async function cadastrar(dados) {
    const resposta = await api.post('/Autenticacao/cadastrar', dados)
    setUsuario(resposta.data.data)
    return resposta.data.data
  }

  async function sair() {
    try { await api.post('/Autenticacao/logout') } finally { setUsuario(null) }
  }

  const valor = useMemo(() => ({
    usuario,
    carregando,
    estaAutenticado: Boolean(usuario),
    ehAdministrador: usuario?.perfil === 'Administrador',
    entrar,
    cadastrar,
    sair
  }), [usuario, carregando])

  return <AutenticacaoContext.Provider value={valor}>{children}</AutenticacaoContext.Provider>
}

export function useAutenticacao() {
  const contexto = useContext(AutenticacaoContext)
  if (!contexto) throw new Error('useAutenticacao deve ser usado dentro de AutenticacaoProvider.')
  return contexto
}