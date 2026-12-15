import { useContext } from 'react'
import { ListaDesejosContext } from './contextosInternos'

export function useListaDesejos() {
  const contexto = useContext(ListaDesejosContext)
  if (!contexto) throw new Error('useListaDesejos deve ser usado dentro de ListaDesejosProvider.')
  return contexto
}
