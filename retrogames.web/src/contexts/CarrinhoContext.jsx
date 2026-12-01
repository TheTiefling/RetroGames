import { createContext, useContext, useEffect, useMemo, useState } from 'react'

const CarrinhoContext = createContext(null)
const CHAVE = 'retrogames.carrinho.v1'

function lerCarrinho() {
  try {
    const dados = JSON.parse(localStorage.getItem(CHAVE) || '[]')
    return Array.isArray(dados) ? dados.filter(i => Number.isInteger(i.id) && Number.isInteger(i.quantidade) && i.quantidade >= 1 && i.quantidade <= 10) : []
  } catch { return [] }
}

export function CarrinhoProvider({ children }) {
  const [itens, setItens] = useState(lerCarrinho)
  useEffect(() => { localStorage.setItem(CHAVE, JSON.stringify(itens)) }, [itens])

  function adicionar(jogo, quantidade = 1) {
    const id = Number(jogo?.id)
    const estoque = Number(jogo?.estoque ?? 0)
    if (!id || estoque <= 0) throw new Error('Este jogo está esgotado e não pode ser adicionado.')
    if (!Number.isInteger(quantidade) || quantidade < 1) throw new Error('Informe uma quantidade válida.')
    const existente = itens.find(i => i.id === id)
    const novaQuantidade = (existente?.quantidade ?? 0) + quantidade
    if (novaQuantidade > Math.min(10, estoque)) throw new Error(`Você pode adicionar no máximo ${Math.min(10, estoque)} unidade(s) deste jogo.`)
    const item = { id, nome: jogo.nome, nomePlataforma: jogo.nomePlataforma ?? '', preco: Number(jogo.preco), estoque }
    setItens(atual => existente
      ? atual.map(i => i.id === id ? { ...i, ...item, quantidade: novaQuantidade } : i)
      : [...atual, { ...item, quantidade }])
  }

  function alterarQuantidade(id, quantidade) {
    const item = itens.find(i => i.id === id)
    if (!item) return
    if (!Number.isInteger(quantidade) || quantidade < 1 || quantidade > Math.min(10, item.estoque))
      throw new Error(`A quantidade deve ficar entre 1 e ${Math.min(10, item.estoque)}.`)
    setItens(atual => atual.map(i => i.id === id ? { ...i, quantidade } : i))
  }

  function remover(id) { setItens(atual => atual.filter(i => i.id !== id)) }
  function limpar() { setItens([]) }
  const quantidadeTotal = itens.reduce((soma, i) => soma + i.quantidade, 0)
  const total = itens.reduce((soma, i) => soma + i.preco * i.quantidade, 0)
  const valor = useMemo(() => ({ itens, quantidadeTotal, total, adicionar, alterarQuantidade, remover, limpar }), [itens, quantidadeTotal, total])
  return <CarrinhoContext.Provider value={valor}>{children}</CarrinhoContext.Provider>
}

export function useCarrinho() {
  const contexto = useContext(CarrinhoContext)
  if (!contexto) throw new Error('useCarrinho deve ser usado dentro de CarrinhoProvider.')
  return contexto
}