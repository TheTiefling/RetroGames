import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { pedidoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { MensagemCarregando, MensagemErro, MensagemVazia } from '../../components/MensagensEstado'
import { formatarPreco } from '../../lib/formato'

function formatarData(valor) {
  if (!valor) return '-'
  return new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short' }).format(new Date(valor))
}

export default function MeusPedidos() {
  const [pedidos, setPedidos] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [tentativa, setTentativa] = useState(0)
  useEffect(() => {
    let ativo = true
    pedidoApi.meus().then(dados => { if (ativo) setPedidos(dados) })
      .catch(e => { if (ativo) setErro(obterMensagemErro(e)) })
      .finally(() => { if (ativo) setCarregando(false) })
    return () => { ativo = false }
  }, [tentativa])
  if (carregando) return <MensagemCarregando mensagem="Carregando seus pedidos..." />
  return <section>
    <div className="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4"><div><h1 className="h2 fw-bold mb-1">Meus pedidos</h1><p className="text-secondary mb-0">Acompanhe suas compras realizadas.</p></div><Link to="/" className="btn btn-outline-secondary">Voltar ao catálogo</Link></div>
    {erro && <MensagemErro mensagem={erro} aoTentarNovamente={() => { setErro(''); setCarregando(true); setTentativa(v => v + 1) }} />}
    {!erro && pedidos.length === 0 && <MensagemVazia mensagem="Você ainda não realizou pedidos. Quando finalizar uma compra, ela aparecerá aqui." />}
    <div className="row g-3">{pedidos.map(p => <div className="col-12" key={p.id}><article className="card shadow-sm"><div className="card-body p-3 p-md-4"><div className="d-flex justify-content-between flex-wrap gap-2"><div><h2 className="h5 fw-bold mb-1">Pedido #{p.id}</h2><span className="small text-secondary">{formatarData(p.dataPedido)}</span></div><div className="text-md-end"><span className="badge text-bg-info">{p.situacao}</span><div className="fw-bold fs-5 mt-1">{formatarPreco(p.total)}</div></div></div><hr /><div className="row g-2">{p.itens?.map(i => <div className="col-12 col-md-6" key={`${p.id}-${i.idJogo}`}><div className="d-flex justify-content-between gap-3"><span>{i.nomeJogo} <span className="text-secondary">× {i.quantidade}</span></span><strong>{formatarPreco(i.valorUnitario * i.quantidade)}</strong></div></div>)}</div><div className="mt-3"><Link className="btn btn-outline-primary btn-sm" to={`/meus-pedidos/${p.id}`}>Ver detalhes do pedido</Link></div></div></article></div>)}</div>
  </section>
}
