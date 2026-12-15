import { useContext } from 'react'
import { AutenticacaoContext } from './contextosInternos'

export function useAutenticacao() {
  const contexto = useContext(AutenticacaoContext)
  if (!contexto) throw new Error('useAutenticacao deve ser usado dentro de AutenticacaoProvider.')
  return contexto
}
