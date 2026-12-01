import { useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { useAutenticacao } from '../../contexts/AutenticacaoContext'
import { obterMensagemErro } from '../../api/erros'

export default function Cadastro() {
  const { cadastrar } = useAutenticacao()
  const navegar = useNavigate()
  const local = useLocation()
  const [nome, setNome] = useState('')
  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
  const [confirmacao, setConfirmacao] = useState('')
  const [erro, setErro] = useState('')
  const [enviando, setEnviando] = useState(false)
  async function enviar(evento) {
    evento.preventDefault(); setErro('')
    if (senha !== confirmacao) { setErro('As senhas não coincidem.'); return }
    if (senha.length < 8) { setErro('A senha deve ter pelo menos 8 caracteres.'); return }
    setEnviando(true)
    try { await cadastrar({ nome, email, senha }); navegar(local.state?.from?.pathname || '/', { replace: true }) }
    catch (e) { setErro(obterMensagemErro(e)) }
    finally { setEnviando(false) }
  }
  return <div className="auth-shell"><div className="card auth-card shadow-sm"><div className="card-body p-4 p-md-5">
    <span className="badge text-bg-primary mb-3">RETROGAMES</span><h1 className="h3 fw-bold">Crie sua conta</h1><p className="text-secondary">Faça seu cadastro para colocar clássicos no carrinho.</p>
    {erro && <div className="alert alert-danger" role="alert">{erro}</div>}
    <form onSubmit={enviar}>
      <label className="form-label" htmlFor="nome">Nome</label><input id="nome" className="form-control mb-3" autoComplete="name" required maxLength="150" value={nome} onChange={e => setNome(e.target.value)} />
      <label className="form-label" htmlFor="emailCadastro">E-mail</label><input id="emailCadastro" type="email" className="form-control mb-3" autoComplete="email" required maxLength="150" value={email} onChange={e => setEmail(e.target.value)} />
      <label className="form-label" htmlFor="senhaCadastro">Senha</label><input id="senhaCadastro" type="password" className="form-control mb-3" autoComplete="new-password" required minLength="8" maxLength="200" value={senha} onChange={e => setSenha(e.target.value)} /><div className="form-text mb-3">Use pelo menos 8 caracteres.</div>
      <label className="form-label" htmlFor="confirmacao">Confirme a senha</label><input id="confirmacao" type="password" className="form-control mb-4" autoComplete="new-password" required value={confirmacao} onChange={e => setConfirmacao(e.target.value)} />
      <button className="btn btn-primary w-100 py-2" disabled={enviando}>{enviando ? 'Criando conta...' : 'Criar conta'}</button>
    </form><p className="text-center mb-0 mt-4">Já possui conta? <Link to="/login">Entrar</Link></p>
  </div></div></div>
}