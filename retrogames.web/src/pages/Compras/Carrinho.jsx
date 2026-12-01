import { useState } from 'react'
import { Link } from 'react-router-dom'
import { useCarrinho } from '../../contexts/CarrinhoContext'
import { pedidoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { formatarPreco } from '../../lib/formato'

export default function Carrinho() {
  const { itens, total, alterarQuantidade, remover, limpar } = useCarrinho()
  const [erro, setErro] = useState('')
  const [carregando, setCarregando] = useState(false)
  const [pedidoCriado, setPedidoCriado] = useState(null)
  function atualizar(id, valor) {
    const item = itens.find(i => i.id === id)
    if (valor === '') return
    try { alterarQuantidade(id, Number(valor)); setErro('') }
    catch (e) { setErro(e.message); if (item) setTimeout(() => setErro(''), 2500) }
  }
  async function finalizar() {
    setErro(''); setCarregando(true)
    try {
      const pedido = await pedidoApi.finalizar({ itens: itens.map(i => ({ idJogo: i.id, quantidade: i.quantidade })) })
      limpar(); setPedidoCriado(pedido)
    } catch (e) { setErro(obterMensagemErro(e)) }
    finally { setCarregando(false) }
  }

  if (pedidoCriado) return <section className="purchase-result"><div className="card shadow-sm"><div className="card-body p-4 p-md-5 text-center"><div className="display-5 text-success mb-3">✓</div><h1 className="h3 fw-bold">Pedido realizado!</h1><p>Seu pedido <strong>#{pedidoCriado.id}</strong> foi registrado como <strong>{pedidoCriado.situacao}</strong>.</p><p className="fs-4 fw-bold text-primary">{formatarPreco(pedidoCriado.total)}</p><Link className="btn btn-primary" to="/meus-pedidos">Ver meus pedidos</Link></div></div></section>

  return <section><div className="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4"><div><h1 className="h2 fw-bold mb-1">Meu carrinho</h1><p className="text-secondary mb-0">Confira os itens antes de finalizar.</p></div><Link to="/" className="btn btn-outline-secondary">Continuar comprando</Link></div>
    {erro && <div className="alert alert-danger" role="alert">{erro}</div>}
    {itens.length === 0 ? <div className="card border-0 bg-light"><div className="card-body text-center py-5"><h2 className="h5">Seu carrinho está vazio</h2><p className="text-secondary">Explore o catálogo e adicione seus jogos favoritos.</p><Link className="btn btn-primary" to="/">Ir ao catálogo</Link></div></div> : <div className="row g-4"><div className="col-12 col-lg-8"><div className="card shadow-sm"><div className="list-group list-group-flush">{itens.map(item => <div className="list-group-item p-3" key={item.id}><div className="row align-items-center g-3"><div className="col"><span className="small text-secondary">{item.nomePlataforma}</span><h2 className="h6 fw-bold mb-1">{item.nome}</h2><span className="text-secondary small">{formatarPreco(item.preco)} cada</span></div><div className="col-5 col-md-3"><label className="form-label small mb-1" htmlFor={`quantidade-${item.id}`}>Quantidade</label><input id={`quantidade-${item.id}`} type="number" min="1" max={Math.min(10, item.estoque)} className="form-control" value={item.quantidade} onChange={e => atualizar(item.id, e.target.value === '' ? '' : e.target.value)} onBlur={e => { if (e.target.value === '') atualizar(item.id, '1') }} /></div><div className="col-12 col-md-3 text-md-end"><strong>{formatarPreco(item.preco * item.quantidade)}</strong><button className="btn btn-link text-danger d-block ms-md-auto p-0 mt-1" onClick={() => remover(item.id)}>Remover</button></div></div></div>)}</div></div></div>
      <div className="col-12 col-lg-4"><div className="card shadow-sm"><div className="card-body"><h2 className="h5 fw-bold">Resumo do pedido</h2><div className="d-flex justify-content-between my-3"><span className="text-secondary">Itens</span><span>{itens.reduce((s, i) => s + i.quantidade, 0)}</span></div><hr /><div className="d-flex justify-content-between align-items-center mb-3"><strong>Total</strong><strong className="fs-4 text-primary">{formatarPreco(total)}</strong></div><button className="btn btn-primary w-100 py-2" disabled={carregando || !itens.length} onClick={finalizar}>{carregando ? 'Finalizando compra...' : 'Finalizar compra'}</button><p className="small text-secondary mt-3 mb-0">O preço e o estoque são conferidos novamente pelo servidor no momento da compra.</p></div></div></div></div>}
  </section>
}