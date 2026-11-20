import { Link } from 'react-router-dom'
import { formatarPreco } from '../lib/formato'

function CardJogo({ jogo }) {
  return (
    <div className="col">
      <div className="card h-100 shadow-sm">
        <div className="card-body d-flex flex-column">
          <div className="d-flex justify-content-between align-items-start gap-2 mb-2">
            <span className="badge text-bg-secondary">
              {jogo.nomePlataforma}
            </span>

            {jogo.estoque > 0 ? (
              <span className="badge text-bg-success">Disponível</span>
            ) : (
              <span className="badge text-bg-danger">Esgotado</span>
            )}
          </div>

          <h5 className="card-title">{jogo.nome}</h5>

          <p className="text-muted small mb-1">
            Lançamento: {jogo.anoLancamento}
          </p>

          <p className="text-muted small mb-2">
            Condição: {jogo.descricaoCondicao}
          </p>

          <div className="mb-3">
            {jogo.generos?.map((genero) => (
              <span key={genero} className="badge text-bg-light border me-1 mb-1">
                {genero}
              </span>
            ))}
          </div>

          <div className="mt-auto">
            <h5 className="text-primary fw-bold">
              {formatarPreco(jogo.preco)}
            </h5>

            {jogo.estoque > 0 ? (
              <p className="small text-success">
                {jogo.estoque} unidade(s) em estoque
              </p>
            ) : (
              <p className="small text-danger">
                Produto indisponível no momento.
              </p>
            )}

            <Link
              to={`/jogos/${jogo.id}`}
              className="btn btn-outline-primary w-100"
            >
              Ver detalhes
            </Link>
          </div>
        </div>
      </div>
    </div>
  )
}

export default CardJogo
