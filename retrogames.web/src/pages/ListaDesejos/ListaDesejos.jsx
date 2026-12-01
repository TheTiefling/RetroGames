import { Link } from 'react-router-dom'
import CardJogo from '../../components/CardJogo'
import { useListaDesejos } from '../../contexts/ListaDesejosContext'

function ListaDesejos() {
  const { jogos, limpar } = useListaDesejos()

  return (
    <section>
      <div className="d-flex justify-content-between align-items-start flex-wrap gap-3 mb-4">
        <div>
          <h1 className="fw-bold mb-2">Minha lista de desejos</h1>
          <p className="text-muted mb-0">
            Guarde os jogos que chamaram sua atenção e volte a eles quando quiser.
          </p>
        </div>
        {jogos.length > 0 && (
          <button type="button" className="btn btn-outline-danger" onClick={limpar}>
            Limpar lista
          </button>
        )}
      </div>

      {jogos.length === 0 ? (
        <div className="card border-0 shadow-sm">
          <div className="card-body text-center py-5">
            <div className="display-5 mb-3" aria-hidden="true">♡</div>
            <h2 className="h4">Sua lista ainda está vazia</h2>
            <p className="text-muted">
              Explore o catálogo e use o botão "Adicionar à lista" nos jogos que deseja guardar.
            </p>
            <Link to="/" className="btn btn-primary mt-2">Explorar catálogo</Link>
          </div>
        </div>
      ) : (
        <>
          <p className="text-muted small mb-3">
            {jogos.length} {jogos.length === 1 ? 'jogo salvo' : 'jogos salvos'} neste navegador.
            Para remover um item, use o botão vermelho no cartão.
          </p>
          <div className="row row-cols-1 row-cols-md-2 row-cols-lg-3 g-4">
            {jogos.map((jogo) => <CardJogo key={jogo.id} jogo={jogo} />)}
          </div>
        </>
      )}
    </section>
  )
}

export default ListaDesejos