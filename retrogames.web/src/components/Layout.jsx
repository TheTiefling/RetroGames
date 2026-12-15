import { Link, Outlet, useNavigate } from 'react-router-dom'
import { useAutenticacao } from '../contexts/useAutenticacao'
import { useCarrinho } from '../contexts/useCarrinho'
import { useListaDesejos } from '../contexts/useListaDesejos'

export default function Layout() {
  const { usuario, estaAutenticado, ehAdministrador, sair } = useAutenticacao()
  const { quantidadeTotal } = useCarrinho()
  const { quantidade } = useListaDesejos()
  const navegar = useNavigate()
  async function encerrarSessao() { try { await sair() } finally { navegar('/', { replace: true }) } }
  return <div className="app-shell">
    <nav className="navbar navbar-expand-lg navbar-dark rg-navbar sticky-top" aria-label="Navegação principal">
      <div className="container">
        <Link className="navbar-brand fw-bold d-flex align-items-center gap-2" to="/"><span className="brand-mark">R</span><span>RetroGames</span></Link>
        <button className="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#menuPrincipal" aria-controls="menuPrincipal" aria-expanded="false" aria-label="Alternar navegação"><span className="navbar-toggler-icon" /></button>
        <div className="collapse navbar-collapse" id="menuPrincipal"><ul className="navbar-nav ms-auto align-items-lg-center gap-lg-2">
          <li className="nav-item"><Link className="nav-link" to="/">Catálogo</Link></li>
          <li className="nav-item"><Link className="nav-link" to="/lista-desejos">Lista de desejos <span className="badge rounded-pill text-bg-danger">{quantidade}</span></Link></li>
          {estaAutenticado && <>
            <li className="nav-item"><Link className="nav-link" to="/carrinho">Carrinho <span className="badge rounded-pill text-bg-primary">{quantidadeTotal}</span></Link></li>
            <li className="nav-item"><Link className="nav-link" to="/meus-pedidos">Meus pedidos</Link></li>
            {ehAdministrador && <li className="nav-item dropdown">
              <button className="nav-link dropdown-toggle btn btn-link" type="button" data-bs-toggle="dropdown" aria-expanded="false">Administração</button>
              <ul className="dropdown-menu dropdown-menu-end">
                <li><Link className="dropdown-item" to="/admin/jogos">Jogos</Link></li>
                <li><Link className="dropdown-item" to="/admin/plataformas">Plataformas</Link></li>
                <li><Link className="dropdown-item" to="/admin/pedidos">Pedidos</Link></li>
                <li><Link className="dropdown-item" to="/admin/generos">Gêneros</Link></li>
              </ul>
            </li>}
            <li className="nav-item"><span className="nav-link small text-white-50">Olá, {usuario?.nome}</span></li>
            <li className="nav-item"><button className="btn btn-outline-light btn-sm" onClick={encerrarSessao}>Sair</button></li>
          </>}
          {!estaAutenticado && <li className="nav-item"><Link className="btn btn-primary btn-sm px-3" to="/login">Entrar</Link></li>}
        </ul></div>
      </div>
    </nav>
    <main className="container py-4 py-md-5"><Outlet /></main>
    <footer className="rg-footer mt-auto"><div className="container py-4 d-flex justify-content-between flex-wrap gap-2"><span className="fw-semibold">RetroGames</span><span className="text-white-50 small">Sua loja de jogos clássicos.</span></div></footer>
  </div>
}
