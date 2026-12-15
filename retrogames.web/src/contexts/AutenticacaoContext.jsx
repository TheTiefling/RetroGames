import { AutenticacaoContext } from './contextosInternos'
import { useCallback, useEffect, useMemo, useState } from 'react'
import { autenticacaoApi } from '../api/servicos'


export function AutenticacaoProvider({ children }) {
  const [usuario, setUsuario] = useState(null)
  const [carregando, setCarregando] = useState(true)

  useEffect(() => {
    let ativo = true
    const expirada = () => { if (ativo) setUsuario(null) }
    window.addEventListener('sessao:expirada', expirada)
    autenticacaoApi.usuarioAtual()
      .then(dados => { if (ativo) setUsuario(dados) })
      .catch(() => { if (ativo) setUsuario(null) })
      .finally(() => { if (ativo) setCarregando(false) })
    return () => {
      ativo = false
      window.removeEventListener('sessao:expirada', expirada)
    }
  }, [])

  const entrar = useCallback(async credenciais => {
    const dados = await autenticacaoApi.entrar(credenciais)
    setUsuario(dados)
    return dados
  }, [])

  const cadastrar = useCallback(async dadosCadastro => {
    const dados = await autenticacaoApi.cadastrar(dadosCadastro)
    setUsuario(dados)
    return dados
  }, [])

  const sair = useCallback(async () => {
    try {
      await autenticacaoApi.sair()
    } finally {
      setUsuario(null)
    }
  }, [])

  const valor = useMemo(() => ({
    usuario,
    carregando,
    estaAutenticado: Boolean(usuario),
    ehAdministrador: usuario?.perfil === 'Administrador',
    entrar,
    cadastrar,
    sair
  }), [usuario, carregando, entrar, cadastrar, sair])

  return <AutenticacaoContext.Provider value={valor}>{children}</AutenticacaoContext.Provider>
}
