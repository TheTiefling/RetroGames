import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { useAutenticacao } from '../../contexts/useAutenticacao'
import { pedidoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { MensagemCarregando, MensagemErro } from '../../components/MensagensEstado'
import { formatarPreco } from '../../lib/formato'

function formatarData(valor) {
  if (!valor) return '-'
  return new Intl.DateTimeFormat('pt-BR', { dateStyle: 'long', timeStyle: 'short' }).format(new Date(valor))
}

export default function DetalhePedido() {
  const { id } = useParams()
  const { ehAdministrador } = useAutenticacao()
  const rotaVoltar = ehAdministrador ? '/admin/pedidos' : '/meus-pedidos'
  const [resultadoPedido, setResultadoPedido] = useState({
    id: null,
    pedido: null,
    carregando: true,
    erro: ''
  })

  useEffect(() => {
    let ativo = true

    pedidoApi.buscarPorId(id).then(
      dados => {
        if (ativo) setResultadoPedido({ id, pedido: dados, carregando: false, erro: '' })
      },
      erroApi => {
        if (ativo) setResultadoPedido({
          id,
          pedido: null,
          carregando: false,
          erro: obterMensagemErro(erroApi)
        })
      }
    )

    return () => { ativo = false }
  }, [id])

  const estadoAtual = resultadoPedido.id === id
    ? resultadoPedido
    : { pedido: null, carregando: true, erro: '' }
  const { pedido, carregando, erro } = estadoAtual
  if (carregando) return <MensagemCarregando mensagem="Carregando detalhes do pedido..." />
  if (erro) return <section><MensagemErro mensagem={erro} /><Link to={rotaVoltar} className="btn btn-outline-secondary">Voltar aos pedidos</Link></section>
  if (!pedido) return null
  return <section>
    <Link to={rotaVoltar} className="btn btn-outline-secondary btn-sm mb-3">← Voltar aos pedidos</Link>
    <div className="d-flex flex-wrap justify-content-between align-items-start gap-3 mb-4"><div><h1 className="h2 fw-bold mb-1">Pedido #{pedido.id}</h1><p className="text-secondary mb-0">Realizado em {formatarData(pedido.dataPedido)}</p></div><span className="badge text-bg-info fs-6">{pedido.situacao}</span></div>
    <div className="card shadow-sm"><div className="card-body p-3 p-md-4"><h2 className="h5 fw-bold mb-3">Itens do pedido</h2>
      {pedido.itens?.map(item => <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 border-bottom py-3" key={item.idJogo}><div><div className="fw-semibold">{item.nomeJogo}</div><small className="text-secondary">{item.quantidade} × {formatarPreco(item.valorUnitario)}</small></div><strong>{formatarPreco(item.quantidade * item.valorUnitario)}</strong></div>)}
      <div className="d-flex justify-content-between align-items-center pt-3"><span className="fw-semibold">Total do pedido</span><strong className="fs-4 text-primary">{formatarPreco(pedido.total)}</strong></div>
    </div></div>
  </section>
}
