$ErrorActionPreference = 'Stop'

# Localiza o projeto sem depender da pasta em que este script foi executado.
$caminhos = @(
    'C:\Users\theti\Desktop\Códigos\Retrogames Project\RetroGames',
    (Join-Path $env:USERPROFILE 'Desktop\Códigos\Retrogames Project\RetroGames'),
    (Get-Location).Path
) | Select-Object -Unique

$raiz = $null
foreach ($caminho in $caminhos) {
    if ($caminho -and (Test-Path (Join-Path $caminho 'RetroGames.slnx')) -and
        (Test-Path (Join-Path $caminho 'retrogames.web\package.json'))) {
        $raiz = (Resolve-Path $caminho).Path
        break
    }
}
if (-not $raiz) {
    throw 'Não encontrei a raiz do RetroGames. Abra o PowerShell na pasta que contém RetroGames.slnx e execute novamente.'
}

$frontend = Join-Path $raiz 'retrogames.web'
$arquivosObrigatorios = @(
    'src\App.jsx',
    'src\main.jsx',
    'src\components\Layout.jsx',
    'src\components\CardJogo.jsx',
    'src\pages\Catalogo\DetalheJogo.jsx',
    'package.json'
)
foreach ($relativo in $arquivosObrigatorios) {
    if (-not (Test-Path (Join-Path $frontend $relativo))) {
        throw "Arquivo obrigatório não encontrado: retrogames.web\$relativo. Nenhuma alteração foi feita."
    }
}

function Substituir-Obrigatorio {
    param(
        [string]$Texto,
        [string]$Alvo,
        [string]$Novo,
        [string]$Descricao
    )
    if (-not $Texto.Contains($Alvo)) {
        throw "Não encontrei o ponto de integração '$Descricao'. O código atual parece diferente do esperado; nenhuma alteração foi feita."
    }
    return $Texto.Replace($Alvo, $Novo)
}

# Lê e valida todos os pontos de integração antes de gravar qualquer arquivo.
$arquivoApp = Join-Path $frontend 'src\App.jsx'
$arquivoMain = Join-Path $frontend 'src\main.jsx'
$arquivoLayout = Join-Path $frontend 'src\components\Layout.jsx'
$arquivoCard = Join-Path $frontend 'src\components\CardJogo.jsx'
$arquivoDetalhe = Join-Path $frontend 'src\pages\Catalogo\DetalheJogo.jsx'

$app = [System.IO.File]::ReadAllText($arquivoApp)
$main = [System.IO.File]::ReadAllText($arquivoMain)
$layout = [System.IO.File]::ReadAllText($arquivoLayout)
$card = [System.IO.File]::ReadAllText($arquivoCard)
$detalhe = [System.IO.File]::ReadAllText($arquivoDetalhe)

if ($app -match 'ListaDesejos') { throw 'A rota da Lista de desejos já parece existir em App.jsx. Para evitar duplicação, não alterei nenhum arquivo.' }
if ($main -match 'ListaDesejosProvider') { throw 'O provider da Lista de desejos já parece existir em main.jsx. Para evitar duplicação, não alterei nenhum arquivo.' }
if ($layout -match 'useListaDesejos') { throw 'O menu já parece integrado à Lista de desejos. Para evitar duplicação, não alterei nenhum arquivo.' }
if ($card -match 'useListaDesejos') { throw 'O card já parece integrado à Lista de desejos. Para evitar duplicação, não alterei nenhum arquivo.' }
if ($detalhe -match 'useListaDesejos') { throw 'A tela de detalhes já parece integrada à Lista de desejos. Para evitar duplicação, não alterei nenhum arquivo.' }

$app = Substituir-Obrigatorio $app "import MeusPedidos from './pages/Compras/MeusPedidos'" "import MeusPedidos from './pages/Compras/MeusPedidos'`r`nimport ListaDesejos from './pages/ListaDesejos/ListaDesejos'" 'importação de MeusPedidos'
$rotaCatalogoNova = '<Route path="/" element={<Catalogo />} />' + "`r`n    " + '<Route path="/lista-desejos" element={<ListaDesejos />} />'
$app = Substituir-Obrigatorio $app '<Route path="/" element={<Catalogo />} />' $rotaCatalogoNova 'rota do catálogo' 

$main = Substituir-Obrigatorio $main "import App from './App.jsx'" "import App from './App.jsx'`r`nimport { ListaDesejosProvider } from './contexts/ListaDesejosContext'" 'importação do App'
$padraoProvider = '<CarrinhoProvider>\s*<App\s*/>\s*</CarrinhoProvider>'
if ([regex]::Matches($main, $padraoProvider).Count -ne 1) {
    throw 'Não encontrei exatamente um bloco CarrinhoProvider envolvendo App em main.jsx. Nenhuma alteração foi feita.'
}
$regexProvider = [regex]::new($padraoProvider)
$main = $regexProvider.Replace($main, '<CarrinhoProvider><ListaDesejosProvider><App /></ListaDesejosProvider></CarrinhoProvider>', 1)

$layout = Substituir-Obrigatorio $layout "import { useCarrinho } from '../contexts/CarrinhoContext'" "import { useCarrinho } from '../contexts/CarrinhoContext'`r`nimport { useListaDesejos } from '../contexts/ListaDesejosContext'" 'importação do carrinho no menu'
$layout = Substituir-Obrigatorio $layout 'const { quantidadeTotal } = useCarrinho()' "const { quantidadeTotal } = useCarrinho()`r`n  const { quantidade } = useListaDesejos()" 'contador do carrinho no menu'
# Insere o novo item dentro da lista principal de navegação, sem depender
# da formatação ou da posição exata do link do Catálogo no JSX.
$padraoListaMenu = '(?s)<ul\b[^>]*className\s*=\s*["''][^"'']*navbar-nav[^"'']*["''][^>]*>.*?</ul>'
$listaMenuMatch = [regex]::Match($layout, $padraoListaMenu)
if (-not $listaMenuMatch.Success) {
    throw 'Não encontrei a lista principal de navegação (ul.navbar-nav) em Layout.jsx. Nenhuma alteração foi gravada.'
}
$novoItemMenu = @'
              <li className="nav-item">
                <Link className="nav-link" to="/lista-desejos">
                  Lista de desejos <span className="badge rounded-pill text-bg-danger">{quantidade}</span>
                </Link>
              </li>
'@
$conteudoListaMenu = $listaMenuMatch.Value
$posicaoFechamentoMenu = $conteudoListaMenu.LastIndexOf('</ul>', [System.StringComparison]::OrdinalIgnoreCase)
if ($posicaoFechamentoMenu -lt 0) {
    throw 'A lista principal de navegação não possui fechamento </ul>. Nenhuma alteração foi gravada.'
}
$conteudoListaMenu = $conteudoListaMenu.Insert($posicaoFechamentoMenu, $novoItemMenu)
$layout = $layout.Substring(0, $listaMenuMatch.Index) + $conteudoListaMenu + $layout.Substring($listaMenuMatch.Index + $listaMenuMatch.Length)

$card = Substituir-Obrigatorio $card "import { formatarPreco } from '../lib/formato'" "import { formatarPreco } from '../lib/formato'`r`nimport { useListaDesejos } from '../contexts/ListaDesejosContext'" 'importação de preço no card'
$card = Substituir-Obrigatorio $card 'function CardJogo({ jogo }) {' "function CardJogo({ jogo }) {`r`n  const { alternar, contem } = useListaDesejos()`r`n  const estaSalvo = contem(jogo.id)" 'início do componente CardJogo'
$blocoLink = @'
            <Link
              to={`/jogos/${jogo.id}`}
              className="btn btn-outline-primary w-100"
            >
              Ver detalhes
            </Link>
'@
$blocoLinkNovo = @'
            <button
              type="button"
              className={`btn w-100 mb-2 ${estaSalvo ? 'btn-danger' : 'btn-outline-danger'}`}
              aria-pressed={estaSalvo}
              onClick={() => alternar(jogo)}
            >
              {estaSalvo ? '♥ Remover da lista' : '♡ Adicionar à lista'}
            </button>
            <Link
              to={`/jogos/${jogo.id}`}
              className="btn btn-outline-primary w-100"
            >
              Ver detalhes
            </Link>
'@
$card = Substituir-Obrigatorio $card $blocoLink $blocoLinkNovo 'botão Ver detalhes no card do jogo'

$detalhe = Substituir-Obrigatorio $detalhe "import { useCarrinho } from '../../contexts/CarrinhoContext'" "import { useCarrinho } from '../../contexts/CarrinhoContext'`r`nimport { useListaDesejos } from '../../contexts/ListaDesejosContext'" 'importação do carrinho nos detalhes'
$detalhe = Substituir-Obrigatorio $detalhe '  const { id } = useParams()' "  const { id } = useParams()`r`n  const { alternar, contem } = useListaDesejos()" 'parâmetro id nos detalhes'
$blocoTituloNovo = '<h1 className="fw-bold">{jogo.nome}</h1>' + @'
              <button
                type="button"
                className={`btn btn-sm mt-2 ${contem(jogo.id) ? 'btn-danger' : 'btn-outline-danger'}`}
                aria-pressed={contem(jogo.id)}
                onClick={() => alternar(jogo)}
              >
                {contem(jogo.id) ? '♥ Remover da lista de desejos' : '♡ Adicionar à lista de desejos'}
              </button>
'@
$detalhe = Substituir-Obrigatorio $detalhe '<h1 className="fw-bold">{jogo.nome}</h1>' $blocoTituloNovo 'título do jogo na tela de detalhes'

# Conteúdo novo: contexto, página e documentação breve para a apresentação.
$contexto = @'
import { createContext, useContext, useEffect, useMemo, useState } from 'react'

const CHAVE_ARMAZENAMENTO = 'retrogames:lista-desejos:v1'
const ListaDesejosContext = createContext(null)

function lerListaSalva() {
  try {
    const valor = window.localStorage.getItem(CHAVE_ARMAZENAMENTO)
    const lista = valor ? JSON.parse(valor) : []
    return Array.isArray(lista) ? lista : []
  } catch {
    return []
  }
}

function normalizarJogo(jogo) {
  const id = Number(jogo?.id)
  if (!Number.isInteger(id) || id <= 0) {
    throw new Error('Não foi possível salvar este jogo: identificador inválido.')
  }

  const generos = Array.isArray(jogo.generos)
    ? jogo.generos
        .map((genero) => typeof genero === 'string' ? genero : genero?.nome)
        .filter((genero) => typeof genero === 'string' && genero.trim())
    : []

  return {
    id,
    nome: String(jogo.nome || 'Jogo sem nome'),
    nomePlataforma: String(jogo.nomePlataforma || 'Plataforma não informada'),
    anoLancamento: jogo.anoLancamento ?? '—',
    descricaoCondicao: String(jogo.descricaoCondicao || 'Condição não informada'),
    preco: Number(jogo.preco) || 0,
    estoque: Number(jogo.estoque) || 0,
    generos
  }
}

export function ListaDesejosProvider({ children }) {
  const [jogos, setJogos] = useState(lerListaSalva)

  useEffect(() => {
    try {
      window.localStorage.setItem(CHAVE_ARMAZENAMENTO, JSON.stringify(jogos))
    } catch (erro) {
      console.error('Não foi possível persistir a lista de desejos neste navegador.', erro)
    }
  }, [jogos])

  function adicionar(jogo) {
    const novoJogo = normalizarJogo(jogo)
    setJogos((atuais) => atuais.some((item) => item.id === novoJogo.id)
      ? atuais
      : [novoJogo, ...atuais])
  }

  function remover(id) {
    const idNumerico = Number(id)
    setJogos((atuais) => atuais.filter((item) => item.id !== idNumerico))
  }

  function alternar(jogo) {
    const id = Number(jogo?.id)
    setJogos((atuais) => {
      if (atuais.some((item) => item.id === id)) {
        return atuais.filter((item) => item.id !== id)
      }
      return [normalizarJogo(jogo), ...atuais]
    })
  }

  function contem(id) {
    const idNumerico = Number(id)
    return jogos.some((item) => item.id === idNumerico)
  }

  function limpar() {
    setJogos([])
  }

  const valor = useMemo(() => ({
    jogos,
    quantidade: jogos.length,
    adicionar,
    remover,
    alternar,
    contem,
    limpar
  }), [jogos])

  return (
    <ListaDesejosContext.Provider value={valor}>
      {children}
    </ListaDesejosContext.Provider>
  )
}

export function useListaDesejos() {
  const contexto = useContext(ListaDesejosContext)
  if (!contexto) {
    throw new Error('useListaDesejos deve ser usado dentro de ListaDesejosProvider.')
  }
  return contexto
}
'@

$pagina = @'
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
'@

$documentacao = @'
# Funcionalidade proposta: Lista de desejos

## Objetivo
Permitir que o cliente guarde jogos pelos quais se interessou para encontrá-los novamente com facilidade, sem precisar refazer a busca no catálogo.

## História de usuário
Como cliente da RetroGames, quero adicionar jogos a uma lista de desejos para organizar os títulos que pretendo comprar ou consultar depois.

## Requisitos funcionais
- O cliente pode adicionar ou remover um jogo pela página do catálogo ou pela tela de detalhes.
- O menu apresenta a quantidade de jogos salvos.
- A página "Minha lista de desejos" exibe os jogos salvos e permite removê-los individualmente ou limpar a lista.
- O mesmo jogo não aparece duplicado.
- A lista permanece salva após atualizar ou fechar e reabrir o navegador, usando `localStorage`.

## Critérios de aceitação
1. Ao adicionar um jogo, o contador do menu aumenta e o jogo aparece na lista.
2. Ao adicionar novamente um jogo já salvo, não é criado um item duplicado.
3. Ao remover um jogo, ele deixa de aparecer na lista e o contador diminui.
4. Ao limpar a lista, nenhum jogo permanece salvo.
5. Após recarregar a página, os itens salvos continuam disponíveis no mesmo navegador.

## Decisão técnica e limite conhecido
A funcionalidade foi implementada no front-end com React Context e `localStorage`. Os dados ficam no navegador e não são sincronizados entre dispositivos nem entre navegadores. Não foi necessário alterar a API ou o banco de dados, mantendo o escopo pequeno e isolado.
'@

# Cria backup somente dos arquivos que serão alterados e preserva possíveis versões anteriores.
$backup = Join-Path $raiz ('Backup_ListaDesejos_' + (Get-Date -Format 'yyyyMMdd_HHmmss'))
New-Item -ItemType Directory -Path $backup -Force | Out-Null
$arquivosAlterados = @(
    'retrogames.web\src\App.jsx',
    'retrogames.web\src\main.jsx',
    'retrogames.web\src\components\Layout.jsx',
    'retrogames.web\src\components\CardJogo.jsx',
    'retrogames.web\src\pages\Catalogo\DetalheJogo.jsx'
)
foreach ($relativo in $arquivosAlterados) {
    $origem = Join-Path $raiz $relativo
    $destino = Join-Path $backup $relativo
    New-Item -ItemType Directory -Path (Split-Path $destino -Parent) -Force | Out-Null
    Copy-Item -LiteralPath $origem -Destination $destino -Force
}

$novosArquivos = @(
    'retrogames.web\src\contexts\ListaDesejosContext.jsx',
    'retrogames.web\src\pages\ListaDesejos\ListaDesejos.jsx',
    'docs\FUNCIONALIDADE_LISTA_DE_DESEJOS.md'
)
foreach ($relativo in $novosArquivos) {
    if (Test-Path (Join-Path $raiz $relativo)) {
        throw "O arquivo novo já existe: $relativo. O backup foi criado em $backup; nenhum arquivo existente foi sobrescrito."
    }
}

function Gravar-Arquivo([string]$Relativo, [string]$Conteudo) {
    $destino = Join-Path $raiz $Relativo
    New-Item -ItemType Directory -Path (Split-Path $destino -Parent) -Force | Out-Null
    [System.IO.File]::WriteAllText($destino, $Conteudo, [System.Text.UTF8Encoding]::new($false))
}

try {
    [System.IO.File]::WriteAllText($arquivoApp, $app, [System.Text.UTF8Encoding]::new($false))
    [System.IO.File]::WriteAllText($arquivoMain, $main, [System.Text.UTF8Encoding]::new($false))
    [System.IO.File]::WriteAllText($arquivoLayout, $layout, [System.Text.UTF8Encoding]::new($false))
    [System.IO.File]::WriteAllText($arquivoCard, $card, [System.Text.UTF8Encoding]::new($false))
    [System.IO.File]::WriteAllText($arquivoDetalhe, $detalhe, [System.Text.UTF8Encoding]::new($false))

    Gravar-Arquivo 'retrogames.web\src\contexts\ListaDesejosContext.jsx' $contexto
    Gravar-Arquivo 'retrogames.web\src\pages\ListaDesejos\ListaDesejos.jsx' $pagina
    Gravar-Arquivo 'docs\FUNCIONALIDADE_LISTA_DE_DESEJOS.md' $documentacao

    Write-Host "`nFuncionalidade aplicada. Executando build do front-end..." -ForegroundColor Cyan
    Push-Location $frontend
    try {
        & npm run build
        if ($LASTEXITCODE -ne 0) { throw "npm run build falhou com código $LASTEXITCODE." }
    }
    finally {
        Pop-Location
    }

    Write-Host "`nSUCESSO: Lista de desejos implementada e build do front-end aprovado." -ForegroundColor Green
    Write-Host "Backup dos arquivos anteriores: $backup" -ForegroundColor Yellow
    Write-Host 'A lista é salva no navegador atual; não é sincronizada entre dispositivos.' -ForegroundColor Cyan
    Write-Host 'Próximo teste: abrir o catálogo, adicionar um jogo, acessar Lista de desejos, atualizar a página e remover o jogo.' -ForegroundColor Cyan
}
catch {
    Write-Host "`nFalha durante a implementação/validação: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host 'Restaurando os arquivos anteriores...' -ForegroundColor Yellow
    foreach ($relativo in $arquivosAlterados) {
        $origem = Join-Path $backup $relativo
        $destino = Join-Path $raiz $relativo
        if (Test-Path $origem) { Copy-Item -LiteralPath $origem -Destination $destino -Force }
    }
    foreach ($relativo in $novosArquivos) {
        $destino = Join-Path $raiz $relativo
        if (Test-Path $destino) { Remove-Item -LiteralPath $destino -Force }
    }
    Write-Host "Backup preservado em: $backup" -ForegroundColor Yellow
    throw
}