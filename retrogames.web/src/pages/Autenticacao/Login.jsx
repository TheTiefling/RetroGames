import { useState } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { useAutenticacao } from '../../contexts/useAutenticacao'
import { obterMensagemErro } from '../../api/erros'

export default function Login() {
  const { entrar } = useAutenticacao()
  const navegar = useNavigate()
  const [params] = useSearchParams()
  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
  const [erro, setErro] = useState('')
  const [enviando, setEnviando] = useState(false)
  async function enviar(evento) {
    evento.preventDefault(); setErro(''); setEnviando(true)
    try {
      await entrar({ email, senha })
      const destino = params.get('voltarPara') || '/'
      navegar(destino.startsWith('/') && !destino.startsWith('//') ? destino : '/', { replace: true })
    } catch (e) { setErro(obterMensagemErro(e, 'E-mail ou senha inválidos.')) }
    finally { setEnviando(false) }
  }
  return <div className="auth-shell"><div className="card auth-card shadow-sm"><div className="card-body p-4 p-md-5">
    <span className="badge text-bg-primary mb-3">RETROGAMES</span><h1 className="h3 fw-bold">Bem-vindo de volta</h1><p className="text-secondary">Entre para continuar suas compras e acompanhar seus pedidos.</p>
    {erro && <div className="alert alert-danger" role="alert">{erro}</div>}
    <form onSubmit={enviar}>
      <label className="form-label" htmlFor="email">E-mail</label><input id="email" type="email" className="form-control mb-3" autoComplete="email" required maxLength="150" value={email} onChange={e => setEmail(e.target.value)} />
      <label className="form-label" htmlFor="senha">Senha</label><input id="senha" type="password" className="form-control mb-4" autoComplete="current-password" required value={senha} onChange={e => setSenha(e.target.value)} />
      <button className="btn btn-primary w-100 py-2" disabled={enviando}>{enviando ? 'Entrando...' : 'Entrar'}</button>
    </form><p className="text-center mb-0 mt-4">Ainda não tem conta? <Link to={params.get('voltarPara') ? `/cadastro?voltarPara=${encodeURIComponent(params.get('voltarPara'))}` : '/cadastro'}>Cadastre-se</Link></p>
  </div></div></div>
}
