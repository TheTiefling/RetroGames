import { useEffect, useState } from 'react'
import { generoApi } from '../../api/servicos'
import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros'
import { MensagemCarregando, MensagemErro, MensagemVazia } from '../../components/MensagensEstado'

export default function Generos() {
  const [generos, setGeneros] = useState([])
  const [nome, setNome] = useState('')
  const [edicao, setEdicao] = useState(null)
  const [carregando, setCarregando] = useState(true)
  const [salvando, setSalvando] = useState(false)
  const [erro, setErro] = useState('')
  const [erroNome, setErroNome] = useState('')
  const [tentativa, setTentativa] = useState(0)
  useEffect(() => {
    let ativo = true

    async function carregar() {
      try {
        const lista = await generoApi.listar()
        if (ativo) {
          setGeneros(lista)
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
  function editar(g) { setEdicao(g.id); setNome(g.nome); setErro(''); setErroNome(''); document.getElementById('form-genero')?.scrollIntoView({ behavior: 'smooth' }) }
  function cancelar() { setEdicao(null); setNome(''); setErro(''); setErroNome('') }
  async function salvar(e) {
    e.preventDefault(); setErro(''); setErroNome(''); setSalvando(true)
    try {
      if (edicao) await generoApi.alterar(edicao, { nome: nome.trim() })
      else await generoApi.inserir({ nome: nome.trim() })
      cancelar(); setCarregando(true); setErro(''); setTentativa(v => v + 1)
    } catch (ex) { setErroNome(obterErrosDosCampos(ex).nome || ''); setErro(obterMensagemErro(ex)) }
    finally { setSalvando(false) }
  }
  async function excluir(g) {
    if (!window.confirm(`Deseja excluir o gênero "${g.nome}"?`)) return
    try { await generoApi.excluir(g.id); if (edicao === g.id) cancelar(); setCarregando(true); setErro(''); setTentativa(v => v + 1) }
    catch (e) { setErro(obterMensagemErro(e)) }
  }
  return <section>
    <div className="mb-4"><h1 className="h2 fw-bold mb-1">Manutenção de gêneros</h1><p className="text-secondary mb-0">Inclua, altere e exclua gêneros usados na classificação dos jogos.</p></div>
    {erro && <MensagemErro mensagem={erro} aoTentarNovamente={() => { setCarregando(true); setErro(''); setTentativa(v => v + 1) }} />}
    <div className="card shadow-sm mb-4" id="form-genero"><div className="card-body p-3 p-md-4"><h2 className="h5 fw-bold">{edicao ? 'Editar gênero' : 'Novo gênero'}</h2><form onSubmit={salvar} noValidate><div className="row g-2 align-items-end"><div className="col-12 col-md-8"><label className="form-label" htmlFor="nomeGenero">Nome</label><input id="nomeGenero" className={`form-control ${erroNome ? 'is-invalid' : ''}`} maxLength="100" value={nome} onChange={e => { setNome(e.target.value); setErroNome('') }} required />{erroNome && <div className="invalid-feedback">{erroNome}</div>}</div><div className="col-12 col-md-4 d-flex gap-2"><button className="btn btn-primary" disabled={salvando}>{salvando ? 'Salvando...' : edicao ? 'Salvar' : 'Cadastrar'}</button>{edicao && <button type="button" className="btn btn-outline-secondary" onClick={cancelar}>Cancelar</button>}</div></div></form></div></div>
    {carregando ? <MensagemCarregando mensagem="Carregando gêneros..." /> : generos.length === 0 ? <MensagemVazia mensagem="Nenhum gênero cadastrado." /> : <div className="card shadow-sm"><div className="table-responsive"><table className="table table-hover align-middle mb-0"><thead className="table-light"><tr><th>Gênero</th><th className="text-end">Ações</th></tr></thead><tbody>{generos.map(g => <tr key={g.id}><td className="fw-semibold">{g.nome}</td><td className="text-end text-nowrap"><button className="btn btn-outline-primary btn-sm me-2" onClick={() => editar(g)}>Editar</button><button className="btn btn-outline-danger btn-sm" onClick={() => excluir(g)}>Excluir</button></td></tr>)}</tbody></table></div></div>}
  </section>
}
