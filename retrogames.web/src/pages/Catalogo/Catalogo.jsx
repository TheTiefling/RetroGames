import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import {
  jogoApi,
  plataformaApi,
  generoApi
} from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import CardJogo from '../../components/CardJogo'
import Paginacao from '../../components/Paginacao'
import {
  MensagemCarregando,
  MensagemErro,
  MensagemVazia
} from '../../components/MensagensEstado'

const TAMANHO_PAGINA = 12

function Catalogo() {
  const [searchParams, setSearchParams] = useSearchParams()

  const busca = searchParams.get('busca') || ''
  const idPlataforma = searchParams.get('idPlataforma') || ''
  const idGenero = searchParams.get('idGenero') || ''
  const pagina = Math.max(1, Number(searchParams.get('pagina')) || 1)

  const [buscaInput, setBuscaInput] = useState(busca)
  const [plataformas, setPlataformas] = useState([])
  const [generos, setGeneros] = useState([])
  const [jogos, setJogos] = useState([])
  const [totalPaginas, setTotalPaginas] = useState(0)

  const [carregandoFiltros, setCarregandoFiltros] = useState(true)
  const [carregandoJogos, setCarregandoJogos] = useState(true)
  const [erroFiltros, setErroFiltros] = useState('')
  const [erroJogos, setErroJogos] = useState('')

  const [tentativaFiltros, setTentativaFiltros] = useState(0)
  const [tentativaJogos, setTentativaJogos] = useState(0)

  useEffect(() => {
    setBuscaInput(busca)
  }, [busca])

  useEffect(() => {
    async function carregarFiltros() {
      setCarregandoFiltros(true)
      setErroFiltros('')

      try {
        const [listaPlataformas, listaGeneros] = await Promise.all([
          plataformaApi.listar(),
          generoApi.listar()
        ])

        setPlataformas(listaPlataformas)
        setGeneros(listaGeneros)
      } catch (erroApi) {
        setErroFiltros(obterMensagemErro(erroApi))
      } finally {
        setCarregandoFiltros(false)
      }
    }

    carregarFiltros()
  }, [tentativaFiltros])

  useEffect(() => {
    async function carregarJogos() {
      setCarregandoJogos(true)
      setErroJogos('')

      try {
        const resultado = await jogoApi.listar({
          Busca: busca || undefined,
          IdPlataforma: idPlataforma || undefined,
          IdGenero: idGenero || undefined,
          Pagina: pagina,
          TamanhoPagina: TAMANHO_PAGINA
        })

        setJogos(resultado.itens || [])
        setTotalPaginas(resultado.totalPaginas || 0)
      } catch (erroApi) {
        setJogos([])
        setTotalPaginas(0)
        setErroJogos(obterMensagemErro(erroApi))
      } finally {
        setCarregandoJogos(false)
      }
    }

    carregarJogos()
  }, [
    busca,
    idPlataforma,
    idGenero,
    pagina,
    tentativaJogos
  ])

  function atualizarFiltro(nome, valor) {
    const novosParametros = new URLSearchParams(searchParams)

    if (valor) {
      novosParametros.set(nome, valor)
    } else {
      novosParametros.delete(nome)
    }

    novosParametros.delete('pagina')
    setSearchParams(novosParametros)
  }

  function pesquisar(evento) {
    evento.preventDefault()
    atualizarFiltro('busca', buscaInput.trim())
  }

  function mudarPagina(novaPagina) {
    const novosParametros = new URLSearchParams(searchParams)

    if (novaPagina > 1) {
      novosParametros.set('pagina', String(novaPagina))
    } else {
      novosParametros.delete('pagina')
    }

    setSearchParams(novosParametros)
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  return (
    <section>
      <div className="mb-4">
        <h1 className="fw-bold">Catálogo de Jogos</h1>
        <p className="text-muted">
          Encontre seus jogos clássicos favoritos.
        </p>
      </div>

      {erroFiltros && (
        <MensagemErro
          mensagem={erroFiltros}
          aoTentarNovamente={() => setTentativaFiltros(v => v + 1)}
        />
      )}

      <div className="card shadow-sm mb-4">
        <div className="card-body">
          <form onSubmit={pesquisar}>
            <div className="row g-3 align-items-end">
              <div className="col-12 col-md-6">
                <label htmlFor="busca" className="form-label">
                  Buscar jogo
                </label>
                <input
                  id="busca"
                  type="search"
                  className="form-control"
                  placeholder="Digite o nome do jogo..."
                  value={buscaInput}
                  onChange={(evento) => setBuscaInput(evento.target.value)}
                />
              </div>

              <div className="col-12 col-md-3">
                <label htmlFor="plataforma" className="form-label">
                  Plataforma
                </label>
                <select
                  id="plataforma"
                  className="form-select"
                  value={idPlataforma}
                  disabled={carregandoFiltros || !!erroFiltros}
                  onChange={(evento) =>
                    atualizarFiltro('idPlataforma', evento.target.value)
                  }
                >
                  <option value="">Todas as plataformas</option>
                  {plataformas.map((plataforma) => (
                    <option key={plataforma.id} value={plataforma.id}>
                      {plataforma.nome}
                    </option>
                  ))}
                </select>
              </div>

              <div className="col-12 col-md-3">
                <label htmlFor="genero" className="form-label">
                  Gênero
                </label>
                <select
                  id="genero"
                  className="form-select"
                  value={idGenero}
                  disabled={carregandoFiltros || !!erroFiltros}
                  onChange={(evento) =>
                    atualizarFiltro('idGenero', evento.target.value)
                  }
                >
                  <option value="">Todos os gêneros</option>
                  {generos.map((genero) => (
                    <option key={genero.id} value={genero.id}>
                      {genero.nome}
                    </option>
                  ))}
                </select>
              </div>

              <div className="col-12">
                <button type="submit" className="btn btn-primary">
                  Pesquisar
                </button>

                <button
                  type="button"
                  className="btn btn-outline-secondary ms-2"
                  onClick={() => {
                    setBuscaInput('')
                    setSearchParams({})
                  }}
                >
                  Limpar filtros
                </button>
              </div>
            </div>
          </form>
        </div>
      </div>

      {carregandoJogos ? (
        <MensagemCarregando mensagem="Carregando jogos..." />
      ) : erroJogos ? (
        <MensagemErro
          mensagem={erroJogos}
          aoTentarNovamente={() => setTentativaJogos(v => v + 1)}
        />
      ) : jogos.length === 0 ? (
        <MensagemVazia mensagem="Nenhum jogo encontrado com esses filtros." />
      ) : (
        <>
          <div className="d-flex justify-content-between align-items-center mb-3">
            <h2 className="h5 mb-0">Jogos disponíveis</h2>
            <span className="text-muted small">
              Página {pagina} de {totalPaginas}
            </span>
          </div>

          <div className="row row-cols-1 row-cols-md-2 row-cols-lg-3 g-4">
            {jogos.map((jogo) => (
              <CardJogo key={jogo.id} jogo={jogo} />
            ))}
          </div>

          <Paginacao
            pagina={pagina}
            totalPaginas={totalPaginas}
            aoMudarPagina={mudarPagina}
          />
        </>
      )}
    </section>
  )
}

export default Catalogo
