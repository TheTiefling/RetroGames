# Sprint — Módulo de Compras e versão completa (C01–C08)

## Objetivo

Entregar o fluxo de loja do RetroGames: cadastro de cliente, carrinho, finalização, consulta e detalhe de pedidos, gestão administrativa de pedidos e manutenção de gêneros.

## Escopo

| Código | História | Camadas e telas |
|---|---|---|
| C01 | Como visitante, quero criar uma conta Cliente para realizar compras. | `AutenticacaoController`, `AutenticacaoService`, validador, tela `/cadastro`. |
| C02 | Como cliente autenticado, quero acessar Carrinho e Meus pedidos sem ver Administração. | `AutenticacaoContext`, `Layout`, `RotaProtegida`. |
| C03 | Como cliente, quero montar e alterar meu carrinho antes de comprar. | `CarrinhoContext`, `Carrinho`, `localStorage`. |
| C04 | Como cliente autenticado, quero finalizar o pedido com preço e estoque verificados pelo servidor. | `PedidoController`, `PedidoService`, repositories de pedido/itens/jogos. |
| C05 | Como cliente, quero consultar meus pedidos mais recentes. | `GET /api/Pedido/meus`, `MeusPedidos`. |
| C06 | Como cliente ou administrador, quero consultar os detalhes de um pedido autorizado. | `GET /api/Pedido/{id}`, `PedidoService.BuscarPorIdAsync`, `DetalhePedido`. |
| C07 | Como administrador, quero listar pedidos, filtrar por situação e atualizar sua situação. | `GET /api/Pedido`, `PUT /api/Pedido/{id}/situacao`, `GET /api/SituacaoPedido`, tela `/admin/pedidos`. |
| C08 | Como administrador, quero incluir, alterar e excluir gêneros do catálogo. | CRUD `/api/Genero`, `GeneroService`, `GeneroRepository`, tela `/admin/generos`. |

## Regras e critérios de aceite

Os critérios de aceite oficiais C01–C08, códigos HTTP e códigos de negócio estão consolidados em `docs/ESPECIFICACAO_TECNICA.md` e `AGENTS.md`. Em particular:

- Pedido sem sessão: 401, código 4.
- Pedido vazio ou quantidade inválida: 400, código 3.
- Jogo inexistente/inativo: 400, código 110.
- Estoque insuficiente: 409, código 111.
- Pedido inexistente: 404, código 109.
- Pedido de outro cliente: 403, código 113.
- Situação inexistente: 404, código 112.
- Gênero duplicado: 409, código 107.
- Gênero associado a jogos: 409, código 108.

## Banco

Os scripts estão em `database/` e podem ser executados novamente sem apagar o banco:

1. `01_criar_banco.sql` — estrutura de catálogo, usuário e relações.
2. `02_modulo_compras.sql` — situação, pedido e item de pedido.
3. `03_dados_iniciais.sql` — perfis, condições, plataformas, gêneros e jogos de exemplo.
4. `04_utf8mb4.sql` — normalização de charset de tabelas existentes.

Não há usuário nem senha real no seed; o administrador inicial é criado pelo hosted service usando `.env`.

## Testes

A suíte inclui testes com xUnit v3 e Moq para `PedidoService`, `PlataformaService`, `JogoService`, `GeneroService` e `CondicaoJogoService`, além dos validadores de pedido e de jogo. Os testes unitários não conectam ao MySQL. O fluxo de compra e a transação também precisam ser testados no banco do ambiente real.

## Registro de processo

A organização anterior do quadro de Sprint ocorreu retrospectivamente, após parte da implementação. Este documento registra o escopo técnico consolidado, mas não afirma que o quadro foi movimentado continuamente nem que o professor teve acesso desde o primeiro dia. Essa pendência histórica deve ser registrada com transparência no quadro e não pode ser corrigida retroativamente por documentação.

## Checklist de validação da entrega

- [ ] `dotnet restore RetroGames.slnx`.
- [ ] `dotnet test RetroGames.slnx`.
- [ ] `npm ci`, `npm run lint` e `npm run build` em `retrogames.web`.
- [ ] SQL executado em ordem em uma cópia segura do banco de teste.
- [ ] Teste manual com cliente e administrador em Linux.
- [ ] Verificação de 401, 403, 404, 409 e dos códigos de negócio.
- [ ] Teste visual em 360 px e 1366 px.
- [ ] Confirmação de acentos e caracteres especiais em catálogo, formulários e mensagens.
