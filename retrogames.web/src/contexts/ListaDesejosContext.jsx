import { createContext, useContext, useEffect, useMemo, useState } from 'react'

const CHAVE_ARMAZENAMENTO = 'retrogames:lista-desejos:v1'
const ListaDesejosContext = createContext(null)

function lerListaSalva() {
  try {
    const valor = window.localStorage.getItem(CHAVE_ARMAZENAMENTO)
    const lista = valor ? JSON.parse(valor) : []
    return Array.isArray(lista) ? lista : []
  } catch {
    return []
  }
}

function normalizarJogo(jogo) {
  const id = Number(jogo?.id)
  if (!Number.isInteger(id) || id <= 0) {
    throw new Error('Não foi possível salvar este jogo: identificador inválido.')
  }

  const generos = Array.isArray(jogo.generos)
    ? jogo.generos
        .map((genero) => typeof genero === 'string' ? genero : genero?.nome)
        .filter((genero) => typeof genero === 'string' && genero.trim())
    : []

  return {
    id,
    nome: String(jogo.nome || 'Jogo sem nome'),
    nomePlataforma: String(jogo.nomePlataforma || 'Plataforma não informada'),
    anoLancamento: jogo.anoLancamento ?? '—',
    descricaoCondicao: String(jogo.descricaoCondicao || 'Condição não informada'),
    preco: Number(jogo.preco) || 0,
    estoque: Number(jogo.estoque) || 0,
    generos
  }
}

export function ListaDesejosProvider({ children }) {
  const [jogos, setJogos] = useState(lerListaSalva)

  useEffect(() => {
    try {
      window.localStorage.setItem(CHAVE_ARMAZENAMENTO, JSON.stringify(jogos))
    } catch (erro) {
      console.error('Não foi possível persistir a lista de desejos neste navegador.', erro)
    }
  }, [jogos])

  function adicionar(jogo) {
    const novoJogo = normalizarJogo(jogo)
    setJogos((atuais) => atuais.some((item) => item.id === novoJogo.id)
      ? atuais
      : [novoJogo, ...atuais])
  }

  function remover(id) {
    const idNumerico = Number(id)
    setJogos((atuais) => atuais.filter((item) => item.id !== idNumerico))
  }

  function alternar(jogo) {
    const id = Number(jogo?.id)
    setJogos((atuais) => {
      if (atuais.some((item) => item.id === id)) {
        return atuais.filter((item) => item.id !== id)
      }
      return [normalizarJogo(jogo), ...atuais]
    })
  }

  function contem(id) {
    const idNumerico = Number(id)
    return jogos.some((item) => item.id === idNumerico)
  }

  function limpar() {
    setJogos([])
  }

  const valor = useMemo(() => ({
    jogos,
    quantidade: jogos.length,
    adicionar,
    remover,
    alternar,
    contem,
    limpar
  }), [jogos])

  return (
    <ListaDesejosContext.Provider value={valor}>
      {children}
    </ListaDesejosContext.Provider>
  )
}

export function useListaDesejos() {
  const contexto = useContext(ListaDesejosContext)
  if (!contexto) {
    throw new Error('useListaDesejos deve ser usado dentro de ListaDesejosProvider.')
  }
  return contexto
}