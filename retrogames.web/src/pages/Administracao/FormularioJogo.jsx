import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { condicaoJogoApi, generoApi, jogoApi, plataformaApi } from '../../api/servicos'
import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros'
import { MensagemCarregando } from '../../components/MensagensEstado'

const vazio = { nome: '', descricao: '', anoLancamento: '', preco: '', estoque: '0', idPlataforma: '', idCondicaoJogo: '', idsGeneros: [] }

export default function FormularioJogo() {
  const { id } = useParams()
  const editar = Boolean(id)
  const navegar = useNavigate()
  const [form, setForm] = useState(vazio)
  const [plataformas, setPlataformas] = useState([])
  const [generos, setGeneros] = useState([])
  const [condicoes, setCondicoes] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [salvando, setSalvando] = useState(false)
  const [erro, setErro] = useState('')
  const [errosCampos, setErrosCampos] = useState({})

  useEffect(() => {
    let ativo = true
    async function carregar() {
      setCarregando(true); setErro('')
      try {
        const [listaPlataformas, listaGeneros, listaCondicoes, jogo] = await Promise.all([
          plataformaApi.listar(), generoApi.listar(), condicaoJogoApi.listar(),
          editar ? jogoApi.buscarPorId(id) : Promise.resolve(null)
        ])
        if (!ativo) return
        setPlataformas(listaPlataformas); setGeneros(listaGeneros); setCondicoes(listaCondicoes)
        if (jogo) setForm({
          nome: jogo.nome ?? '', descricao: jogo.descricao ?? '', anoLancamento: String(jogo.anoLancamento ?? ''),
          preco: String(jogo.preco ?? ''), estoque: String(jogo.estoque ?? 0), idPlataforma: String(jogo.idPlataforma ?? ''),
          idCondicaoJogo: String(jogo.idCondicaoJogo ?? ''), idsGeneros: jogo.generos?.map(g => g.id) ?? []
        })
      } catch (e) { if (ativo) setErro(obterMensagemErro(e)) }
      finally { if (ativo) setCarregando(false) }
    }
    carregar()
    return () => { ativo = false }
  }, [id, editar])

  function alterarCampo(evento) {
    const { name, value } = evento.target
    setForm(atual => ({ ...atual, [name]: value }))
    setErrosCampos(atual => ({ ...atual, [name]: '' }))
  }
  function alternarGenero(idGenero) {
    setForm(atual => ({ ...atual, idsGeneros: atual.idsGeneros.includes(idGenero)
      ? atual.idsGeneros.filter(idAtual => idAtual !== idGenero)
      : [...atual.idsGeneros, idGenero] }))
    setErrosCampos(atual => ({ ...atual, idsGeneros: '' }))
  }
  async function salvar(evento) {
    evento.preventDefault(); setErro(''); setErrosCampos({}); setSalvando(true)
    const dados = {
      nome: form.nome.trim(), descricao: form.descricao.trim() || null,
      anoLancamento: Number(form.anoLancamento), preco: Number(form.preco), estoque: Number(form.estoque),
      idPlataforma: Number(form.idPlataforma), idCondicaoJogo: Number(form.idCondicaoJogo),
      idsGeneros: form.idsGeneros.map(Number)
    }
    try {
      if (editar) await jogoApi.alterar(Number(id), dados)
      else await jogoApi.inserir(dados)
      navegar('/admin/jogos', { replace: true })
    } catch (e) { setErrosCampos(obterErrosDosCampos(e)); setErro(obterMensagemErro(e)) }
    finally { setSalvando(false) }
  }

  if (carregando) return <MensagemCarregando mensagem={editar ? 'Carregando jogo...' : 'Preparando formulário...'} />
  return <section>
    <div className="mb-4"><Link to="/admin/jogos" className="btn btn-outline-secondary btn-sm mb-3">← Voltar aos jogos</Link><h1 className="h2 fw-bold">{editar ? 'Editar jogo' : 'Novo jogo'}</h1><p className="text-secondary">Informe os dados e selecione pelo menos um gênero.</p></div>
    {erro && <div className="alert alert-danger" role="alert">{erro}</div>}
    <form className="card shadow-sm" onSubmit={salvar} noValidate><div className="card-body p-3 p-md-4"><div className="row g-3">
      <div className="col-12 col-md-8"><label className="form-label" htmlFor="nomeJogo">Nome</label><input id="nomeJogo" name="nome" maxLength="150" className={`form-control ${errosCampos.nome ? 'is-invalid' : ''}`} value={form.nome} onChange={alterarCampo} required />{errosCampos.nome && <div className="invalid-feedback">{errosCampos.nome}</div>}</div>
      <div className="col-12 col-md-4"><label className="form-label" htmlFor="anoJogo">Ano de lançamento</label><input id="anoJogo" name="anoLancamento" type="number" min="1970" max="2100" className={`form-control ${errosCampos.anoLancamento ? 'is-invalid' : ''}`} value={form.anoLancamento} onChange={alterarCampo} required />{errosCampos.anoLancamento && <div className="invalid-feedback">{errosCampos.anoLancamento}</div>}</div>
      <div className="col-12"><label className="form-label" htmlFor="descricaoJogo">Descrição</label><textarea id="descricaoJogo" name="descricao" rows="3" maxLength="1000" className={`form-control ${errosCampos.descricao ? 'is-invalid' : ''}`} value={form.descricao} onChange={alterarCampo} />{errosCampos.descricao && <div className="invalid-feedback">{errosCampos.descricao}</div>}</div>
      <div className="col-12 col-md-4"><label className="form-label" htmlFor="precoJogo">Preço (R$)</label><input id="precoJogo" name="preco" type="number" min="0.01" step="0.01" className={`form-control ${errosCampos.preco ? 'is-invalid' : ''}`} value={form.preco} onChange={alterarCampo} required />{errosCampos.preco && <div className="invalid-feedback">{errosCampos.preco}</div>}</div>
      <div className="col-12 col-md-4"><label className="form-label" htmlFor="estoqueJogo">Estoque</label><input id="estoqueJogo" name="estoque" type="number" min="0" step="1" className={`form-control ${errosCampos.estoque ? 'is-invalid' : ''}`} value={form.estoque} onChange={alterarCampo} required />{errosCampos.estoque && <div className="invalid-feedback">{errosCampos.estoque}</div>}</div>
      <div className="col-12 col-md-4"><label className="form-label" htmlFor="plataformaJogo">Plataforma</label><select id="plataformaJogo" name="idPlataforma" className={`form-select ${errosCampos.idPlataforma ? 'is-invalid' : ''}`} value={form.idPlataforma} onChange={alterarCampo} required><option value="">Selecione...</option>{plataformas.map(p => <option key={p.id} value={p.id}>{p.nome}</option>)}</select>{errosCampos.idPlataforma && <div className="invalid-feedback">{errosCampos.idPlataforma}</div>}</div>
      <div className="col-12 col-md-5"><label className="form-label" htmlFor="condicaoJogo">Condição</label><select id="condicaoJogo" name="idCondicaoJogo" className={`form-select ${errosCampos.idCondicaoJogo ? 'is-invalid' : ''}`} value={form.idCondicaoJogo} onChange={alterarCampo} required><option value="">Selecione...</option>{condicoes.map(c => <option key={c.id} value={c.id}>{c.descricao}</option>)}</select>{errosCampos.idCondicaoJogo && <div className="invalid-feedback">{errosCampos.idCondicaoJogo}</div>}</div>
      <div className="col-12"><fieldset className={`border rounded-3 p-3 ${errosCampos.idsGeneros ? 'border-danger' : ''}`}><legend className="float-none w-auto px-2 fs-6 fw-semibold">Gêneros</legend><div className="row g-2">{generos.map(g => <div className="col-6 col-md-4 col-lg-3" key={g.id}><label className="form-check"><input className="form-check-input" type="checkbox" checked={form.idsGeneros.includes(g.id)} onChange={() => alternarGenero(g.id)} /><span className="form-check-label">{g.nome}</span></label></div>)}</div>{errosCampos.idsGeneros && <div className="text-danger small mt-2">{errosCampos.idsGeneros}</div>}</fieldset></div>
    </div><div className="d-flex flex-wrap gap-2 mt-4"><button className="btn btn-primary" disabled={salvando}>{salvando ? 'Salvando...' : 'Salvar jogo'}</button><Link className="btn btn-outline-secondary" to="/admin/jogos">Cancelar</Link></div></div></form>
  </section>
}
