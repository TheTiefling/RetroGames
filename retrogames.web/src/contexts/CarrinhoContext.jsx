import { CarrinhoContext } from './contextosInternos'
import { useCallback, useEffect, useMemo, useState } from 'react'

const CHAVE = 'retrogames.carrinho.v1'

function lerCarrinho() {
  try {
    const dados = JSON.parse(localStorage.getItem(CHAVE) || '[]')
    return Array.isArray(dados)
      ? dados.filter(item => Number.isInteger(item.id) && Number.isInteger(item.quantidade) && item.quantidade >= 1 && item.quantidade <= 10)
      : []
  } catch {
    return []
  }
}

export function CarrinhoProvider({ children }) {
  const [itens, setItens] = useState(lerCarrinho)

  useEffect(() => {
    localStorage.setItem(CHAVE, JSON.stringify(itens))
  }, [itens])

  const adicionar = useCallback((jogo, quantidade = 1) => {
    const id = Number(jogo?.id)
    const estoque = Number(jogo?.estoque ?? 0)
    if (!Number.isInteger(id) || id <= 0 || estoque <= 0) {
      throw new Error('Este jogo está esgotado e não pode ser adicionado.')
    }
    if (!Number.isInteger(quantidade) || quantidade < 1) {
      throw new Error('Informe uma quantidade válida.')
    }

    const existente = itens.find(item => item.id === id)
    const novaQuantidade = (existente?.quantidade ?? 0) + quantidade
    if (novaQuantidade > Math.min(10, estoque)) {
      throw new Error(`Você pode adicionar no máximo ${Math.min(10, estoque)} unidade(s) deste jogo.`)
    }

    const item = {
      id,
      nome: jogo.nome,
      nomePlataforma: jogo.nomePlataforma ?? '',
      preco: Number(jogo.preco),
      estoque
    }
    setItens(atual => existente
      ? atual.map(registro => registro.id === id ? { ...registro, ...item, quantidade: novaQuantidade } : registro)
      : [...atual, { ...item, quantidade }])
  }, [itens])

  const alterarQuantidade = useCallback((id, quantidade) => {
    const item = itens.find(registro => registro.id === id)
    if (!item) return
    if (!Number.isInteger(quantidade) || quantidade < 1 || quantidade > Math.min(10, item.estoque)) {
      throw new Error(`A quantidade deve ficar entre 1 e ${Math.min(10, item.estoque)}.`)
    }
    setItens(atual => atual.map(registro => registro.id === id ? { ...registro, quantidade } : registro))
  }, [itens])

  const remover = useCallback(id => {
    setItens(atual => atual.filter(item => item.id !== id))
  }, [])

  const limpar = useCallback(() => setItens([]), [])

  const quantidadeTotal = itens.reduce((soma, item) => soma + item.quantidade, 0)
  const total = itens.reduce((soma, item) => soma + item.preco * item.quantidade, 0)

  const valor = useMemo(() => ({
    itens,
    quantidadeTotal,
    total,
    adicionar,
    alterarQuantidade,
    remover,
    limpar
  }), [itens, quantidadeTotal, total, adicionar, alterarQuantidade, remover, limpar])

  return <CarrinhoContext.Provider value={valor}>{children}</CarrinhoContext.Provider>
}
