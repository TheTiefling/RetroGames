import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { MensagemCarregando } from './MensagensEstado'
import { useAutenticacao } from '../contexts/AutenticacaoContext'

export default function RotaProtegida() {
  const { estaAutenticado, carregando } = useAutenticacao()
  const local = useLocation()
  if (carregando) return <MensagemCarregando mensagem="Verificando sua sessão..." />
  if (!estaAutenticado) return <Navigate to="/login" replace state={{ from: local }} />
  return <Outlet />
}