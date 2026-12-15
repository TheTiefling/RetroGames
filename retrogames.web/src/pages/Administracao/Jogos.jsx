import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { jogoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { MensagemCarregando, MensagemErro, MensagemVazia } from '../../components/MensagensEstado'
import { formatarPreco } from '../../lib/formato'

const TAMANHO_PAGINA = 10
export default function Jogos() {
  const [buscaInput, setBuscaInput] = useState('')
  const [busca, setBusca] = useState('')
  const [pagina, setPagina] = useState(1)
  const [resultado, setResultado] = useState({ itens: [], totalPaginas: 0, totalItens: 0 })
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [tentativa, setTentativa] = useState(0)
  useEffect(() => {
    let ativo = true

    async function carregar() {
      try {
        const dados = await jogoApi.listar({
          Busca: busca || undefined,
          IncluirInativos: true,
          Pagina: pagina,
          TamanhoPagina: TAMANHO_PAGINA
        })
        if (ativo) {
          setResultado(dados || { itens: [], totalPaginas: 0, totalItens: 0 })
          setErro('')
        }
      } catch (e) {
        if (ativo) {
          setErro(obterMensagemErro(e))
          setResultado({ itens: [], totalPaginas: 0, totalItens: 0 })
        }
      } finally {
        if (ativo) setCarregando(false)
      }
    }

    carregar()
    return () => { ativo = false }
  }, [busca, pagina, tentativa])

  function pesquisar(evento) {
    evento.preventDefault()
    setCarregando(true)
    setErro('')
    setBusca(buscaInput.trim())
    setPagina(1)
    setTentativa(v => v + 1)
  }
  async function desativar(jogo) {
    if (!window.confirm(`Desativar "${jogo.nome}"? O jogo será removido do catálogo público, mas seu histórico será preservado.`)) return
    try { await jogoApi.desativar(jogo.id); setCarregando(true); setErro(''); setTentativa(v => v + 1) } catch (e) { setErro(obterMensagemErro(e)) }
  }
  async function ativar(jogo) {
    if (!window.confirm(`Ativar "${jogo.nome}"? O jogo voltará a aparecer no catálogo público quando estiver disponível para venda.`)) return
    try {
      await jogoApi.ativar(jogo.id)
      setCarregando(true)
      setErro('')
      setTentativa(v => v + 1)
    } catch (e) {
      setErro(obterMensagemErro(e))
    }
  }
  async function excluirPermanentemente(jogo) {
    const confirmar = window.confirm(
      `Excluir permanentemente "${jogo.nome}"? Essa operacao nao pode ser desfeita. Jogos com pedidos associados nao podem ser excluidos.`
    )

    if (!confirmar) return

    try {
      await jogoApi.excluir(jogo.id)
      setCarregando(true)
      setErro('')
      setTentativa(v => v + 1)
    } catch (e) {
      setErro(obterMensagemErro(e))
    }
  }
  return <section>
    <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4"><div><h1 className="h2 fw-bold mb-1">Gerenciar jogos</h1><p className="text-secondary mb-0">A lista inclui jogos ativos e inativos.</p></div><Link to="/admin/jogos/novo" className="btn btn-primary">Novo jogo</Link></div>
    <form className="row g-2 mb-3" onSubmit={pesquisar}><div className="col-12 col-md-8"><label className="visually-hidden" htmlFor="buscaAdminJogo">Buscar jogo</label><input id="buscaAdminJogo" className="form-control" placeholder="Buscar pelo nome do jogo" value={buscaInput} onChange={e => setBuscaInput(e.target.value)} /></div><div className="col-6 col-md-2"><button className="btn btn-outline-primary w-100">Buscar</button></div><div className="col-6 col-md-2"><button type="button" className="btn btn-outline-secondary w-100" onClick={() => { setCarregando(true); setErro(''); setBuscaInput(''); setBusca(''); setPagina(1); setTentativa(v => v + 1) }}>Limpar</button></div></form>
    {erro && <MensagemErro mensagem={erro} aoTentarNovamente={() => { setCarregando(true); setErro(''); setTentativa(v => v + 1) }} />}
    {carregando ? <MensagemCarregando mensagem="Carregando jogos..." /> : resultado.itens?.length === 0 ? <MensagemVazia mensagem="Nenhum jogo encontrado para os filtros informados." /> : <>
      <div className="card shadow-sm"><div className="table-responsive"><table className="table table-hover align-middle mb-0"><thead className="table-light"><tr><th>Jogo</th><th>Plataforma</th><th>Preço</th><th>Estoque</th><th>Situação</th><th className="text-end">Ações</th></tr></thead><tbody>
        {resultado.itens.map(j => <tr key={j.id}><td><div className="fw-semibold">{j.nome}</div><small className="text-secondary">{j.anoLancamento} · {j.descricaoCondicao}</small></td><td>{j.nomePlataforma}</td><td>{formatarPreco(j.preco)}</td><td>{j.estoque}</td><td><span className={`badge ${j.ativo ? 'text-bg-success' : 'text-bg-secondary'}`}>{j.ativo ? 'Ativo' : 'Inativo'}</span></td><td className="text-end text-nowrap"><Link className="btn btn-outline-primary btn-sm me-2" to={`/admin/jogos/${j.id}/editar`}>Editar</Link>{j.ativo ? <button className="btn btn-outline-danger btn-sm" onClick={() => desativar(j)}>Desativar</button> : <button className="btn btn-outline-success btn-sm" onClick={() => ativar(j)}>Ativar</button>} <button className="btn btn-outline-dark btn-sm ms-2" onClick={() => excluirPermanentemente(j)}>Excluir</button></td></tr>)}
      </tbody></table></div></div>
      <div className="d-flex justify-content-between align-items-center mt-3"><span className="small text-secondary">Página {pagina} de {resultado.totalPaginas || 1} · {resultado.totalItens || resultado.itens.length} jogo(s)</span><div className="btn-group"><button className="btn btn-outline-secondary" disabled={pagina <= 1} onClick={() => { setCarregando(true); setErro(''); setPagina(p => p - 1); setTentativa(v => v + 1) }}>Anterior</button><button className="btn btn-outline-secondary" disabled={pagina >= resultado.totalPaginas} onClick={() => { setCarregando(true); setErro(''); setPagina(p => p + 1); setTentativa(v => v + 1) }}>Próxima</button></div></div>
    </>}
  </section>
}
