export function MensagemCarregando({ mensagem = 'Carregando...' }) {
  return (
    <div className="text-center py-5" role="status">
      <div className="spinner-border text-primary" aria-hidden="true"></div>
      <p className="mt-2">{mensagem}</p>
    </div>
  )
}

export function MensagemErro({ mensagem, aoTentarNovamente }) {
  return (
    <div className="alert alert-danger" role="alert">
      <p className="mb-2">{mensagem}</p>
      {aoTentarNovamente && (
        <button
          className="btn btn-outline-danger btn-sm"
          onClick={aoTentarNovamente}
        >
          Tentar novamente
        </button>
      )}
    </div>
  )
}

export function MensagemVazia({ mensagem = 'Nenhum registro encontrado.' }) {
  return (
    <div className="alert alert-info" role="status">
      {mensagem}
    </div>
  )
}
