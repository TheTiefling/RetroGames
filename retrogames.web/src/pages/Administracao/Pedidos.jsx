import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { pedidoApi, situacaoPedidoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { MensagemCarregando, MensagemErro, MensagemVazia } from '../../components/MensagensEstado'
import { formatarPreco } from '../../lib/formato'

function formatarData(valor) {
  return valor ? new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short' }).format(new Date(valor)) : '-'
}

export default function PedidosAdmin() {
  const [situacoes, setSituacoes] = useState([])
  const [filtro, setFiltro] = useState('')
  const [pedidos, setPedidos] = useState([])
  const [selecoes, setSelecoes] = useState({})
  const [carregando, setCarregando] = useState(true)
  const [salvandoId, setSalvandoId] = useState(null)
  const [erro, setErro] = useState('')
  const [tentativa, setTentativa] = useState(0)

  useEffect(() => {
    let ativo = true

    async function carregar() {
      try {
        const [listaSituacoes, listaPedidos] = await Promise.all([
          situacaoPedidoApi.listar(),
          pedidoApi.listarTodos(filtro ? Number(filtro) : undefined)
        ])
        if (ativo) {
          setSituacoes(listaSituacoes)
          setPedidos(listaPedidos)
          setSelecoes(Object.fromEntries(listaPedidos.map(p => [p.id, String(p.idSituacaoPedido)])))
          setErro('')
        }
      } catch (e) {
        if (ativo) setErro(obterMensagemErro(e))
      } finally {
        if (ativo) setCarregando(false)
      }
    }

    carregar()
    return () => { ativo = false }
  }, [filtro, tentativa])

  async function salvarSituacao(pedido) {
    const idSituacao = Number(selecoes[pedido.id])
    if (!idSituacao || idSituacao === pedido.idSituacaoPedido) return
    setSalvandoId(pedido.id); setErro('')
    try { await pedidoApi.alterarSituacao(pedido.id, idSituacao); setCarregando(true); setErro(''); setTentativa(v => v + 1) }
    catch (e) { setErro(obterMensagemErro(e)) }
    finally { setSalvandoId(null) }
  }

  return <section>
    <div className="mb-4"><h1 className="h2 fw-bold mb-1">Gestão de pedidos</h1><p className="text-secondary mb-0">Consulte pedidos de todos os clientes e atualize a situação.</p></div>
    <div className="card shadow-sm mb-3"><div className="card-body"><div className="row align-items-end g-2"><div className="col-12 col-md-6"><label className="form-label" htmlFor="filtroSituacao">Filtrar por situação</label><select id="filtroSituacao" className="form-select" value={filtro} onChange={e => { setCarregando(true); setErro(''); setFiltro(e.target.value) }}><option value="">Todas as situações</option>{situacoes.map(s => <option key={s.id} value={s.id}>{s.descricao}</option>)}</select></div><div className="col-12 col-md-3"><button className="btn btn-outline-primary w-100" onClick={() => { setCarregando(true); setErro(''); setTentativa(v => v + 1) }}>Atualizar lista</button></div></div></div></div>
    {erro && <MensagemErro mensagem={erro} aoTentarNovamente={() => { setCarregando(true); setErro(''); setTentativa(v => v + 1) }} />}
    {carregando ? <MensagemCarregando mensagem="Carregando pedidos..." /> : pedidos.length === 0 ? <MensagemVazia mensagem="Não há pedidos para a situação selecionada." /> : <div className="card shadow-sm"><div className="table-responsive"><table className="table table-hover align-middle mb-0"><thead className="table-light"><tr><th>Pedido</th><th>Cliente</th><th>Data</th><th>Total</th><th>Situação</th><th>Alterar situação</th><th></th></tr></thead><tbody>
      {pedidos.map(p => <tr key={p.id}><td className="fw-semibold">#{p.id}</td><td>Usuário #{p.idUsuario}</td><td>{formatarData(p.dataPedido)}</td><td>{formatarPreco(p.total)}</td><td><span className="badge text-bg-info">{p.situacao}</span></td><td><select aria-label={`Nova situação do pedido ${p.id}`} className="form-select form-select-sm" value={selecoes[p.id] ?? p.idSituacaoPedido} onChange={e => setSelecoes(atual => ({ ...atual, [p.id]: e.target.value }))}>{situacoes.map(s => <option key={s.id} value={s.id}>{s.descricao}</option>)}</select></td><td className="text-nowrap"><button className="btn btn-primary btn-sm me-2" disabled={salvandoId === p.id || Number(selecoes[p.id]) === p.idSituacaoPedido} onClick={() => salvarSituacao(p)}>{salvandoId === p.id ? 'Salvando...' : 'Salvar'}</button><Link className="btn btn-outline-secondary btn-sm" to={`/meus-pedidos/${p.id}`}>Detalhes</Link></td></tr>)}
    </tbody></table></div></div>}
  </section>
}
