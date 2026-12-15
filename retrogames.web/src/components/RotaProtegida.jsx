import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { MensagemCarregando } from './MensagensEstado'
import { useAutenticacao } from '../contexts/useAutenticacao'

export default function RotaProtegida({ somenteAdministrador = false }) {
  const { estaAutenticado, ehAdministrador, carregando } = useAutenticacao()
  const local = useLocation()
  if (carregando) return <MensagemCarregando mensagem="Verificando sua sessão..." />
  if (!estaAutenticado) {
    const destino = `${local.pathname}${local.search}`
    return <Navigate to={`/login?voltarPara=${encodeURIComponent(destino)}`} replace state={{ from: local }} />
  }
  if (somenteAdministrador && !ehAdministrador) return <Navigate to="/" replace />
  return <Outlet />
}
