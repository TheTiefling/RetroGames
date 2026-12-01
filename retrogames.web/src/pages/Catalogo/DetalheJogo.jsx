import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { jogoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { formatarPreco } from '../../lib/formato'
import { useCarrinho } from '../../contexts/CarrinhoContext'
import { useListaDesejos } from '../../contexts/ListaDesejosContext'
import {
  MensagemCarregando,
  MensagemErro
} from '../../components/MensagensEstado'

function DetalheJogo() {
  const { id } = useParams()
  const { alternar, contem } = useListaDesejos()
  const { adicionar } = useCarrinho()
  const [mensagemCarrinho, setMensagemCarrinho] = useState('')

  const [jogo, setJogo] = useState(null)
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [tentativa, setTentativa] = useState(0)

  useEffect(() => {
    let ativo = true

    async function carregarJogo() {
      setCarregando(true)
      setErro('')
      setJogo(null)

      try {
        const resultado = await jogoApi.buscarPorId(id)

        if (ativo) {
          setJogo(resultado)
        }
      } catch (erroApi) {
        if (ativo) {
          setErro(obterMensagemErro(erroApi))
        }
      } finally {
        if (ativo) {
          setCarregando(false)
        }
      }
    }

    carregarJogo()

    return () => {
      ativo = false
    }
  }, [id, tentativa])

  if (carregando) {
    return <MensagemCarregando mensagem="Carregando detalhes do jogo..." />
  }

  if (erro) {
    return (
      <div>
        <MensagemErro
          mensagem={erro}
          aoTentarNovamente={() => setTentativa(v => v + 1)}
        />
        <Link to="/" className="btn btn-outline-primary mt-3">
          Voltar ao catálogo
        </Link>
      </div>
    )
  }

  if (!jogo) {
    return (
      <div className="alert alert-warning">
        Jogo não encontrado.
        <div className="mt-3">
          <Link to="/" className="btn btn-primary">
            Voltar ao catálogo
          </Link>
        </div>
      </div>
    )
  }

  return (
    <section>
      <Link to="/" className="btn btn-outline-secondary mb-4">
        &larr; Voltar ao catálogo
      </Link>

      <div className="card shadow-sm">
        <div className="card-body p-4">
          <div className="d-flex justify-content-between align-items-start flex-wrap gap-2">
            <div>
              <span className="badge text-bg-secondary mb-2">
                {jogo.nomePlataforma}
              </span>

              <h1 className="fw-bold">{jogo.nome}</h1>              <button
                type="button"
                className={`btn btn-sm mt-2 ${contem(jogo.id) ? 'btn-danger' : 'btn-outline-danger'}`}
                aria-pressed={contem(jogo.id)}
                onClick={() => alternar(jogo)}
              >
                {contem(jogo.id) ? '♥ Remover da lista de desejos' : '♡ Adicionar à lista de desejos'}
              </button>
            </div>

            {jogo.estoque > 0 ? (
              <span className="badge text-bg-success">
                Disponível
              </span>
            ) : (
              <span className="badge text-bg-danger">
                Esgotado
              </span>
            )}
          </div>

          <hr />

          <h2 className="h5">Descrição</h2>
          <p className="text-muted">
            {jogo.descricao || 'Nenhuma descrição cadastrada.'}
          </p>

          <div className="row g-3 mt-2">
            <div className="col-12 col-md-6">
              <strong>Ano de lançamento</strong>
              <p>{jogo.anoLancamento}</p>
            </div>

            <div className="col-12 col-md-6">
              <strong>Condição</strong>
              <p>{jogo.descricaoCondicao}</p>
            </div>

            <div className="col-12">
              <strong>Gêneros</strong>
              <div className="mt-1">
                {jogo.generos?.length > 0 ? (
                  jogo.generos.map((genero) => (
                    <span
                      key={genero.id}
                      className="badge text-bg-light border me-2 mb-2"
                    >
                      {genero.nome}
                    </span>
                  ))
                ) : (
                  <p className="text-muted">Nenhum gênero cadastrado.</p>
                )}
              </div>
            </div>
          </div>

          <hr />

          <div className="d-flex justify-content-between align-items-center flex-wrap gap-3">
            <div>
              <span className="text-muted">Preço</span>
              <h2 className="text-primary fw-bold mb-0">
                {formatarPreco(jogo.preco)}
              </h2>
            </div>

            <div className="text-end">
              <span className="text-muted">Estoque</span>
              <p className="fw-bold mb-0">{jogo.estoque} unidade(s)</p>
            </div>
          </div>
          {mensagemCarrinho && <div className="alert alert-info mt-3" role="status">{mensagemCarrinho}</div>}
          <div className="mt-4 d-flex justify-content-end">
            <button className="btn btn-primary btn-lg" disabled={jogo.estoque <= 0} onClick={() => {
              try { adicionar(jogo); setMensagemCarrinho('Jogo adicionado ao carrinho.') }
              catch (erroAdicionar) { setMensagemCarrinho(erroAdicionar.message) }
            }}>{jogo.estoque > 0 ? 'Adicionar ao carrinho' : 'Indisponível'}</button>
          </div>
        </div>
      </div>
    </section>
  )
}

export default DetalheJogo
