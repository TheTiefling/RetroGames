import { useEffect, useState } from 'react'
import { plataformaApi } from '../../api/servicos'
import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros'
import { MensagemCarregando, MensagemErro, MensagemVazia } from '../../components/MensagensEstado'

const vazio = { nome: '', fabricante: '', anoLancamento: '' }

export default function Plataforma() {
  const [plataformas, setPlataformas] = useState([])
  const [form, setForm] = useState(vazio)
  const [edicao, setEdicao] = useState(null)
  const [erro, setErro] = useState('')
  const [errosCampos, setErrosCampos] = useState({})
  const [carregando, setCarregando] = useState(true)
  const [salvando, setSalvando] = useState(false)
  const [tentativa, setTentativa] = useState(0)

  useEffect(() => {
    let ativo = true

    async function carregar() {
      try {
        const lista = await plataformaApi.listar()
        if (ativo) {
          setPlataformas(lista)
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
  }, [tentativa])

  function alterarCampo(evento) {
    const { name, value } = evento.target
    setForm(atual => ({ ...atual, [name]: value }))
    setErrosCampos(atual => ({ ...atual, [name]: '' }))
  }
  function editar(plataforma) {
    setEdicao(plataforma.id)
    setForm({ nome: plataforma.nome, fabricante: plataforma.fabricante, anoLancamento: String(plataforma.anoLancamento) })
    setErro(''); setErrosCampos({})
    document.getElementById('form-plataforma')?.scrollIntoView({ behavior: 'smooth', block: 'start' })
  }
  function cancelar() { setEdicao(null); setForm(vazio); setErro(''); setErrosCampos({}) }
  async function salvar(evento) {
    evento.preventDefault(); setErro(''); setErrosCampos({}); setSalvando(true)
    const dados = { nome: form.nome.trim(), fabricante: form.fabricante.trim(), anoLancamento: Number(form.anoLancamento) }
    try {
      if (edicao) await plataformaApi.alterar(edicao, dados)
      else await plataformaApi.inserir(dados)
      cancelar(); setCarregando(true); setErro(''); setTentativa(v => v + 1)
    } catch (e) { setErrosCampos(obterErrosDosCampos(e)); setErro(obterMensagemErro(e)) }
    finally { setSalvando(false) }
  }
  async function excluir(plataforma) {
    if (!window.confirm(`Deseja excluir a plataforma "${plataforma.nome}"?`)) return
    setErro('')
    try { await plataformaApi.excluir(plataforma.id); if (edicao === plataforma.id) cancelar(); setCarregando(true); setErro(''); setTentativa(v => v + 1) }
    catch (e) { setErro(obterMensagemErro(e)) }
  }

  return <section>
    <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4"><div><h1 className="h2 fw-bold mb-1">Plataformas</h1><p className="text-secondary mb-0">Cadastre e mantenha os consoles do catálogo.</p></div><span className="badge text-bg-secondary">{plataformas.length} cadastrada(s)</span></div>
    {erro && <MensagemErro mensagem={erro} aoTentarNovamente={() => { setCarregando(true); setErro(''); setTentativa(v => v + 1) }} />}
    <div className="card shadow-sm mb-4" id="form-plataforma"><div className="card-body p-3 p-md-4"><h2 className="h5 fw-bold">{edicao ? 'Editar plataforma' : 'Nova plataforma'}</h2>
      <form onSubmit={salvar} noValidate><div className="row g-3">
        <div className="col-12 col-md-5"><label className="form-label" htmlFor="nomePlataforma">Nome</label><input id="nomePlataforma" name="nome" maxLength="80" className={`form-control ${errosCampos.nome ? 'is-invalid' : ''}`} value={form.nome} onChange={alterarCampo} required />{errosCampos.nome && <div className="invalid-feedback">{errosCampos.nome}</div>}</div>
        <div className="col-12 col-md-4"><label className="form-label" htmlFor="fabricante">Fabricante</label><input id="fabricante" name="fabricante" maxLength="80" className={`form-control ${errosCampos.fabricante ? 'is-invalid' : ''}`} value={form.fabricante} onChange={alterarCampo} required />{errosCampos.fabricante && <div className="invalid-feedback">{errosCampos.fabricante}</div>}</div>
        <div className="col-12 col-md-3"><label className="form-label" htmlFor="anoPlataforma">Ano de lançamento</label><input id="anoPlataforma" name="anoLancamento" type="number" min="1970" max="2100" className={`form-control ${errosCampos.anoLancamento ? 'is-invalid' : ''}`} value={form.anoLancamento} onChange={alterarCampo} required />{errosCampos.anoLancamento && <div className="invalid-feedback">{errosCampos.anoLancamento}</div>}</div>
      </div><div className="d-flex gap-2 mt-3"><button className="btn btn-primary" disabled={salvando}>{salvando ? 'Salvando...' : edicao ? 'Salvar alterações' : 'Cadastrar plataforma'}</button>{edicao && <button type="button" className="btn btn-outline-secondary" onClick={cancelar}>Cancelar</button>}</div></form>
    </div></div>
    {carregando ? <MensagemCarregando mensagem="Carregando plataformas..." /> : plataformas.length === 0 ? <MensagemVazia mensagem="Nenhuma plataforma cadastrada." /> : <div className="card shadow-sm"><div className="table-responsive"><table className="table table-hover align-middle mb-0"><thead className="table-light"><tr><th>Nome</th><th>Fabricante</th><th>Ano</th><th className="text-end">Ações</th></tr></thead><tbody>{plataformas.map(p => <tr key={p.id}><td className="fw-semibold">{p.nome}</td><td>{p.fabricante}</td><td>{p.anoLancamento}</td><td className="text-end text-nowrap"><button className="btn btn-outline-primary btn-sm me-2" onClick={() => editar(p)}>Editar</button><button className="btn btn-outline-danger btn-sm" onClick={() => excluir(p)}>Excluir</button></td></tr>)}</tbody></table></div></div>}
  </section>
}
