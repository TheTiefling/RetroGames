# AGENTS.md — Contrato de desenvolvimento do RetroGames

## Objetivo

Manter o RetroGames como uma loja de jogos retrô com catálogo público, contas de clientes, carrinho local, pedidos e administração. Esta especificação é o contrato do repositório; alterações devem preservar as regras abaixo.

## Stack e camadas obrigatórias

- Backend: .NET 10, ASP.NET Core Web API e C#.
- Frontend: React, Vite, JavaScript, Axios e Bootstrap 5.
- Banco: MySQL 8, charset `utf8mb4`.
- Fluxo de dependências: `Controller → Service → Repository`.
- Um Repository por tabela. Não executar SQL em Controller ou Service.
- Controllers cuidam de HTTP, validação do request, mapeamento e envelope.
- Services concentram regras de negócio e composição com LINQ. Transações ficam somente no Service.
- Repositories fazem SQL parametrizado e persistência de uma tabela.
- Não criar procedures, functions, triggers ou ações referenciais (`ON DELETE CASCADE`, `SET NULL` etc.).

## Identidade, perfis e autorização

- `tb_perfil`: `1 = Administrador`, `2 = Cliente`.
- Clientes são criados em `POST /api/Autenticacao/cadastrar`; o perfil é atribuído pelo servidor.
- Senhas são persistidas somente como hash usando `PasswordHasher<Usuario>`.
- Sessão usa cookie `HttpOnly`, `SameSite=Strict`, expiração deslizante de duas horas e `Secure` fora de Development.
- A política global exige usuário autenticado. Toda rota de escrita administrativa exige `Politicas.Administrador` no backend.
- A proteção do React é apenas experiência de navegação; nunca substitui `[Authorize]` na API.
- Nunca versionar `.env`, senhas, hashes de credenciais ou dumps com credenciais.

## Matriz de acesso da API

| Método e rota | Acesso |
|---|---|
| `POST /api/Autenticacao/cadastrar` | Público |
| `POST /api/Autenticacao/login` | Público |
| `POST /api/Autenticacao/logout` | Usuário logado |
| `GET /api/Autenticacao/eu` | Usuário logado |
| `GET /api/Jogo`, `GET /api/Jogo/{id}` | Público; inativos somente são retornados quando solicitado por administrador |
| `POST /api/Jogo`, `PUT /api/Jogo/{id}`, `DELETE /api/Jogo/{id}` (desativação lógica) | Administrador |
| `PUT /api/Jogo/{id}/ativar` | Administrador |
| `DELETE /api/Jogo/{id}/excluir` (exclusão permanente protegida) | Administrador |
| `GET /api/Plataforma`, `GET /api/Plataforma/{id}` | Público |
| `POST /api/Plataforma`, `PUT /api/Plataforma/{id}`, `DELETE /api/Plataforma/{id}` | Administrador |
| `GET /api/Genero`, `GET /api/Genero/{id}` | Público |
| `POST /api/Genero`, `PUT /api/Genero/{id}`, `DELETE /api/Genero/{id}` | Administrador |
| `GET /api/CondicaoJogo` | Público |
| `POST /api/Pedido`, `GET /api/Pedido/meus`, `GET /api/Pedido/{id}` | Usuário logado; detalhe por dono ou administrador |
| `GET /api/Pedido`, `PUT /api/Pedido/{id}/situacao` | Administrador |
| `GET /api/SituacaoPedido` | Administrador |

Todas as respostas HTTP da API devem manter o envelope `responseCode`, `data` (quando houver) e `errorMessage`.

## Requisitos funcionais

### Catálogo e jogos

- Listar, pesquisar, filtrar por plataforma/gênero, paginar e consultar detalhes.
- Cadastro e edição de jogos exigem nome, ano de 1970 a 2100, preço maior que zero, estoque não negativo, plataforma, condição e ao menos um gênero.
- Administrador pode consultar jogos ativos e inativos. Cliente/visitante nunca recebe jogos inativos.
- `DELETE /api/Jogo/{id}` é desativação lógica (`st_ativo = 0`), conforme o requisito original, para preservar histórico de pedidos.
- `PUT /api/Jogo/{id}/ativar` reativa jogo inativo e restaura sua visibilidade pública.
- `DELETE /api/Jogo/{id}/excluir` é uma operação adicional de exclusão física: só pode ser concluída quando não houver itens em `tb_item_pedido`; a remoção dos vínculos `tb_jogo_genero` e do jogo ocorre em transação. Histórico existente ou uma FK concorrente resulta em HTTP 409 / código 114 (`JOGO_POSSUI_PEDIDOS`).
- Uma plataforma não pode ser excluída enquanto possuir jogos.

### Cadastro, carrinho e compras

- Cadastro exige nome, e-mail válido e senha; cria cliente ativo, guarda hash e inicia sessão.
- Carrinho é local ao navegador (`localStorage`), não autentica o usuário e não substitui autorização do servidor.
- Quantidade por item: 1 a 10 e limitada pelo estoque disponível.
- Preço e estoque são sempre recalculados/conferidos no servidor no fechamento.
- O Service cria pedido Pendente, com data UTC, total pelo preço do banco e pedido/itens/baixa de estoque na mesma transação.
- `Meus pedidos` lista somente pedidos do usuário autenticado, do mais recente para o mais antigo.

### Versão completa C06–C08

- C06: `GET /api/Pedido/{id}` mostra situação, data, itens e total. Dono ou administrador pode consultar; outro cliente recebe HTTP 403 / código 113; inexistente recebe HTTP 404 / código 109.
- C07: administrador lista todos os pedidos com `idSituacao` opcional e atualiza situação para Pendente, Pago, Enviado ou Cancelado. Situação inválida: HTTP 404 / código 112; pedido inexistente: HTTP 404 / código 109.
- C08: administrador cria, altera e exclui gêneros. Nome duplicado: HTTP 409 / código 107. Gênero associado a qualquer jogo não pode ser excluído: HTTP 409 / código 108.

## Códigos de negócio

| Código | Constante | HTTP | Mensagem |
|---:|---|---:|---|
| 100 | `PLATAFORMA_NAO_ENCONTRADA` | 404 | Plataforma não encontrada. |
| 101 | `PLATAFORMA_NOME_DUPLICADO` | 409 | Já existe uma plataforma com este nome. |
| 102 | `PLATAFORMA_POSSUI_JOGOS` | 409 | Não é possível excluir: existem jogos desta plataforma. |
| 103 | `JOGO_NAO_ENCONTRADO` | 404 | Jogo não encontrado. |
| 104 | `CONDICAO_NAO_ENCONTRADA` | 404 | Condição de jogo não encontrada. |
| 105 | `GENERO_NAO_ENCONTRADO` | 404 | Gênero não encontrado. |
| 106 | `EMAIL_JA_CADASTRADO` | 409 | Já existe uma conta com este e-mail. |
| 107 | `GENERO_NOME_DUPLICADO` | 409 | Já existe um gênero com este nome. |
| 108 | `GENERO_POSSUI_JOGOS` | 409 | Não é possível excluir: existem jogos com este gênero. |
| 109 | `PEDIDO_NAO_ENCONTRADO` | 404 | Pedido não encontrado. |
| 110 | `JOGO_INDISPONIVEL` | 400 | Um ou mais jogos não estão disponíveis para venda. |
| 111 | `ESTOQUE_INSUFICIENTE` | 409 | Estoque insuficiente. |
| 112 | `SITUACAO_NAO_ENCONTRADA` | 404 | Situação de pedido não encontrada. |
| 113 | `PEDIDO_DE_OUTRO_USUARIO` | 403 | Você não tem acesso a este pedido. |
| 114 | `JOGO_POSSUI_PEDIDOS` | 409 | Não é possível excluir: este jogo possui pedidos associados. |

Códigos HTTP de autenticação/validação: 401 código 4 (não autenticado), 403 código 5 (acesso negado) e 400 código 3 (ModelState inválido).

## Banco de dados e dados fixos

- Banco: `retrogames`.
- Jogos: `tb_jogo` (singular), relações em `tb_jogo_genero`.
- Tabelas de compras: `tb_situacao_pedido`, `tb_pedido`, `tb_item_pedido`.
- Estados fixos: 1 Pendente, 2 Pago, 3 Enviado, 4 Cancelado.
- Condições fixas: 1 Novo, 2 Usado, 3 Recondicionado.
- Perfis fixos: 1 Administrador, 2 Cliente.
- O script de dados iniciais mantém pelo menos 6 plataformas, 8 gêneros e 20 jogos, incluindo jogo inativo e estoque zero. Não inserir usuário de aplicação no seed: o hosted service cria o administrador a partir de variáveis de ambiente.
- Scripts SQL devem ser idempotentes e nunca apagar o banco existente.

## Qualidade e testes

- Testes unitários de Services usam xUnit v3 e Moq, sem conectar ao MySQL.
- Cobrir sucesso, regras de validação, ausência de registros, conflitos e autorização de domínio aplicável.
- A versão completa inclui testes de `PedidoService` e `GeneroService`, além dos Services das aulas anteriores.
- Rodar `dotnet test RetroGames.slnx`, `npm run lint` e `npm run build` antes de entrega.
- Testar manualmente cliente e administrador, APIs, banco, transação, caracteres acentuados e layout em 360 px e 1366 px.
- Não declarar pronto com base apenas em build, Swagger, API iniciada ou login isolado.

## Regras de manutenção

- Atualizar `docs/ESPECIFICACAO_TECNICA.md` sempre que mudar endpoints, tabelas, regras ou testes.
- Não incluir dados reais de acesso da universidade em arquivos versionados.
- Não alterar nomes de rotas, tabelas ou campos exigidos sem atualizar código, SQL, testes e documentação juntos.
