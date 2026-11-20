import { useEffect, useState } from 'react'
import { plataformaApi } from './api/servicos'
import { obterMensagemErro } from './api/erros'

function App() {
  const [plataformas, setPlataformas] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')

  useEffect(() => {
    async function carregarPlataformas() {
      try {
        const dados = await plataformaApi.listar()
        setPlataformas(dados)
      } catch (erroApi) {
        setErro(obterMensagemErro(erroApi))
      } finally {
        setCarregando(false)
      }
    }

    carregarPlataformas()
  }, [])

  return (
    <main className="container py-5">
      <h1 className="mb-4">RetroGames</h1>

      <h2 className="h4">Teste de integração com a API</h2>

      {carregando && <p role="status">Carregando plataformas...</p>}

      {erro && (
        <div className="alert alert-danger" role="alert">
          {erro}
        </div>
      )}

      {!carregando && !erro && (
        <ul className="list-group">
          {plataformas.map((plataforma) => (
            <li className="list-group-item" key={plataforma.id}>
              {plataforma.nome}
            </li>
          ))}
        </ul>
      )}
    </main>
  )
}

export default App
