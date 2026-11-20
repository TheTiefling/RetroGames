function Paginacao({ pagina, totalPaginas, aoMudarPagina }) {
  if (totalPaginas <= 1) {
    return null
  }

  const paginas = Array.from(
    { length: totalPaginas },
    (_, indice) => indice + 1
  )

  return (
    <nav aria-label="Navegação das páginas" className="mt-4">
      <ul className="pagination justify-content-center flex-wrap">
        <li className={`page-item ${pagina <= 1 ? 'disabled' : ''}`}>
          <button
            className="page-link"
            disabled={pagina <= 1}
            onClick={() => aoMudarPagina(pagina - 1)}
          >
            Anterior
          </button>
        </li>

        {paginas.map((numero) => (
          <li
            key={numero}
            className={`page-item ${numero === pagina ? 'active' : ''}`}
          >
            <button
              className="page-link"
              onClick={() => aoMudarPagina(numero)}
              aria-current={numero === pagina ? 'page' : undefined}
            >
              {numero}
            </button>
          </li>
        ))}

        <li className={`page-item ${pagina >= totalPaginas ? 'disabled' : ''}`}>
          <button
            className="page-link"
            disabled={pagina >= totalPaginas}
            onClick={() => aoMudarPagina(pagina + 1)}
          >
            Próxima
          </button>
        </li>
      </ul>
    </nav>
  )
}

export default Paginacao
