# RetroGames — Especificação técnica consolidada

## 1. Visão geral e tecnologia

O RetroGames é um catálogo e comércio de jogos eletrônicos retrô. A solução utiliza .NET 10 / ASP.NET Core Web API, React com Vite, Bootstrap 5, Axios e MySQL. O backend é dividido em Model, Repository, Services, WebApi.ApiModels, WebApi e WebApi.UnitTests.

O fluxo arquitetural é `Controller → Service → Repository`. Controllers são responsáveis por HTTP e mapeamento; Services concentram regras de negócio, LINQ e transações; cada Repository acessa uma tabela por SQL parametrizado.

## 2. Modelo de dados

| Tabela | Finalidade | Campos principais |
|---|---|---|
| `tb_condicao_jogo` | Condição do jogo | `co_condicao_jogo`, `ds_condicao_jogo` |
| `tb_perfil` | Perfil de acesso | `co_perfil`, `ds_perfil` |
| `tb_plataforma` | Plataforma | `co_seq_plataforma`, `no_plataforma`, `no_fabricante`, `nu_ano_lancamento` |
| `tb_genero` | Gênero | `co_seq_genero`, `no_genero` |
| `tb_jogo` | Jogo | `co_seq_jogo`, `no_jogo`, `ds_jogo`, `nu_ano_lancamento`, `vl_preco`, `qt_estoque`, `st_ativo`, `dt_cadastro`, `co_plataforma`, `co_condicao_jogo` |
| `tb_jogo_genero` | Associação N:N | `co_jogo`, `co_genero` |
| `tb_usuario` | Usuário | `co_seq_usuario`, `no_usuario`, `ds_email`, `ds_senha_hash`, `st_ativo`, `dt_cadastro`, `co_perfil` |
| `tb_situacao_pedido` | Situações fixas | `co_situacao_pedido`, `ds_situacao_pedido` |
| `tb_pedido` | Pedido | `co_seq_pedido`, `dt_pedido`, `vl_total`, `co_usuario`, `co_situacao_pedido` |
| `tb_item_pedido` | Itens do pedido | `co_seq_item_pedido`, `qt_item`, `vl_unitario`, `co_pedido`, `co_jogo` |

`tb_jogo` é singular. `tb_item_pedido` tem unicidade por `(co_pedido, co_jogo)`. Não são usados triggers, functions ou ações referenciais em foreign keys. O banco utiliza `utf8mb4`.

Dados fixos: perfis 1 Administrador e 2 Cliente; condições 1 Novo, 2 Usado e 3 Recondicionado; situações 1 Pendente, 2 Pago, 3 Enviado e 4 Cancelado.

## 3. Regras de negócio

### Jogos e catálogo

- Nome obrigatório.
- Ano de lançamento entre 1970 e 2100.
- Preço maior que zero.
- Estoque maior ou igual a zero.
- Plataforma e condição devem existir.
- Pelo menos um gênero válido.
- A listagem pública não apresenta jogos inativos. `IncluirInativos` somente tem efeito para administrador.
- `DELETE /api/Jogo/{id}` mantém a exclusão lógica (`st_ativo = 0`) prevista na especificação original, preservando o registro e seu histórico.
- `PUT /api/Jogo/{id}/ativar` é uma extensão administrativa que reativa um jogo inativo.
- `DELETE /api/Jogo/{id}/excluir` é uma extensão administrativa de exclusão física, permitida somente quando não há itens em `tb_item_pedido`. A operação remove primeiro os vínculos de gênero e depois o jogo, dentro de transação. Se houver histórico ou uma FK concorrente, retorna HTTP 409 / código 114 (`JOGO_POSSUI_PEDIDOS`).
- Plataforma associada a jogos não pode ser excluída.

### Cadastro e autenticação

- Cadastro cria usuário ativo com perfil Cliente.
- Senha é armazenada com `PasswordHasher<Usuario>`.
- Login cria cookie de sessão; `/eu` identifica o usuário autenticado.
- `FallbackPolicy` exige usuário autenticado por padrão; as rotas públicas estão identificadas nos Controllers.

### Carrinho e compra

- Carrinho e lista de desejos são mantidos no `localStorage` do navegador.
- Quantidade por jogo é de 1 a 10 e limitada pelo estoque.
- Preço enviado pelo cliente não é confiável: o servidor consulta o preço atual no banco.
- Finalização exige autenticação, ao menos um jogo, itens distintos, jogos ativos e estoque suficiente.
- Pedido é criado como Pendente, com data UTC; pedido, itens e baixa de estoque usam uma transação no `PedidoService`.
- `Meus pedidos` filtra pelo ID do usuário da sessão e ordena do mais recente para o mais antigo.

### C06 — Detalhe do pedido

`GET /api/Pedido/{id}` retorna situação, data, itens e total. O cliente acessa apenas pedido próprio; administrador acessa qualquer pedido. Pedido ausente: 404, código 109. Pedido de outro cliente: 403, código 113.

### C07 — Gestão de pedidos

`GET /api/Pedido?idSituacao={id}` lista todos os pedidos (filtro opcional) para administrador. `PUT /api/Pedido/{id}/situacao` altera a situação para Pendente, Pago, Enviado ou Cancelado. `GET /api/SituacaoPedido` lista as situações para administrador. Situação inválida: 404, código 112. Pedido ausente: 404, código 109.

### C08 — Manutenção de gêneros

`GET /api/Genero` e `GET /api/Genero/{id}` são públicos. `POST /api/Genero`, `PUT /api/Genero/{id}` e `DELETE /api/Genero/{id}` exigem administrador. Nome repetido: 409, código 107. Gênero usado por algum jogo: exclusão negada com 409, código 108. Operações são implementadas em Controller, Service e Repository.

## 4. Endpoints

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/Autenticacao/cadastrar` | Público |
| POST | `/api/Autenticacao/login` | Público |
| POST | `/api/Autenticacao/logout` | Autenticado |
| GET | `/api/Autenticacao/eu` | Autenticado |
| GET | `/api/Jogo` | Público; inativos só para administrador |
| GET | `/api/Jogo/{id}` | Público; inativos só para administrador |
| POST | `/api/Jogo` | Administrador |
| PUT | `/api/Jogo/{id}` | Administrador |
| DELETE | `/api/Jogo/{id}` (desativação lógica) | Administrador |
| PUT | `/api/Jogo/{id}/ativar` (reativação) | Administrador |
| DELETE | `/api/Jogo/{id}/excluir` (exclusão permanente protegida) | Administrador |
| GET | `/api/Plataforma`, `/api/Plataforma/{id}` | Público |
| POST / PUT / DELETE | `/api/Plataforma`, `/api/Plataforma/{id}` | Administrador |
| GET | `/api/Genero`, `/api/Genero/{id}` | Público |
| POST / PUT / DELETE | `/api/Genero`, `/api/Genero/{id}` | Administrador |
| GET | `/api/CondicaoJogo` | Público |
| POST | `/api/Pedido` | Autenticado |
| GET | `/api/Pedido/meus` | Autenticado |
| GET | `/api/Pedido/{id}` | Dono do pedido ou administrador |
| GET | `/api/Pedido?idSituacao={id}` | Administrador |
| PUT | `/api/Pedido/{id}/situacao` | Administrador |
| GET | `/api/SituacaoPedido` | Administrador |

As respostas preservam o envelope com `responseCode`, `data` e `errorMessage`.

## 5. Códigos de erro

| Código | Constante | HTTP | Mensagem padrão |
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

Autenticação e validação: 401 código 4; 403 de autorização de política código 5; 400 de ModelState código 3.

## 6. Frontend

- Catálogo: `/`.
- Detalhe de jogo: `/jogos/{id}`.
- Lista de desejos: `/lista-desejos`.
- Login e cadastro: `/login` e `/cadastro`.
- Carrinho e pedidos do cliente: `/carrinho`, `/meus-pedidos`, `/meus-pedidos/{id}`.
- Administração: `/admin/jogos`, `/admin/jogos/novo`, `/admin/jogos/{id}/editar`, `/admin/plataformas`, `/admin/pedidos` e `/admin/generos`.
- O cliente não vê Administração. Rotas administrativas exigem perfil Administrador no React e também na API.
- Telas administrativas usam Bootstrap, tabelas responsivas, formulários com validação inline, estados de carregamento e mensagens de erro.

## 7. Testes e rastreabilidade

O projeto contém testes com xUnit v3 e Moq para `PedidoService`, `PlataformaService`, `JogoService`, `GeneroService` e `CondicaoJogoService`. Testes unitários não substituem teste manual de integração com MySQL.

| Requisito | Componentes principais |
|---|---|
| C01 Cadastro | `AutenticacaoController`, `AutenticacaoService`, `CadastroClienteRequestValidator`, tela Cadastro |
| C02 Menu | `AutenticacaoContext`, `Layout`, `RotaProtegida` |
| C03 Carrinho | `CarrinhoContext`, `Carrinho`, `PedidoService` |
| C04 Compra | `PedidoController`, `PedidoService`, `PedidoRepository`, `ItemPedidoRepository` |
| C05 Meus pedidos | `PedidoController`, `PedidoService`, `PedidoRepository`, `MeusPedidos` |
| C06 Detalhe | `PedidoController`, `PedidoService.BuscarPorIdAsync`, `DetalhePedido` |
| C07 Gestão | `PedidoController`, `PedidoService.ListarTodosAsync/AlterarSituacaoAsync`, `SituacaoPedidoController`, `PedidosAdmin` |
| C08 Gêneros | `GeneroController`, `GeneroService`, `GeneroRepository`, `Generos` |

A reativação e a exclusão permanente protegida de jogos são extensões administrativas adicionais, cobertas por `JogoServiceTests`; não substituem a exclusão lógica do requisito original.

## 8. Inicialização

Ver `README.md` na raiz. Executar SQLs em ordem `01_criar_banco.sql`, `02_modulo_compras.sql`, `03_dados_iniciais.sql`; `04_utf8mb4.sql` normaliza tabelas já existentes. Configurar `.env` local com conexão MySQL e credenciais do administrador inicial. Compilar/testar API e frontend antes de apresentação. O script `scripts/validar-linux.sh` executa a validação automatizada sem exigir `sudo`.
