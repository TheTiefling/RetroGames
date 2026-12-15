import { ListaDesejosContext } from './contextosInternos'
import { useCallback, useEffect, useMemo, useState } from 'react'

const CHAVE_ARMAZENAMENTO = 'retrogames:lista-desejos:v1'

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
      .map(genero => typeof genero === 'string' ? genero : genero?.nome)
      .filter(genero => typeof genero === 'string' && genero.trim())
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

  const adicionar = useCallback(jogo => {
    const novoJogo = normalizarJogo(jogo)
    setJogos(atuais => atuais.some(item => item.id === novoJogo.id)
      ? atuais
      : [novoJogo, ...atuais])
  }, [])

  const remover = useCallback(id => {
    const idNumerico = Number(id)
    setJogos(atuais => atuais.filter(item => item.id !== idNumerico))
  }, [])

  const alternar = useCallback(jogo => {
    const id = Number(jogo?.id)
    setJogos(atuais => {
      if (atuais.some(item => item.id === id)) {
        return atuais.filter(item => item.id !== id)
      }
      return [normalizarJogo(jogo), ...atuais]
    })
  }, [])

  const contem = useCallback(id => {
    const idNumerico = Number(id)
    return jogos.some(item => item.id === idNumerico)
  }, [jogos])

  const limpar = useCallback(() => setJogos([]), [])

  const valor = useMemo(() => ({
    jogos,
    quantidade: jogos.length,
    adicionar,
    remover,
    alternar,
    contem,
    limpar
  }), [jogos, adicionar, remover, alternar, contem, limpar])

  return <ListaDesejosContext.Provider value={valor}>{children}</ListaDesejosContext.Provider>
}
