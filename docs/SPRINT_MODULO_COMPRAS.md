# Registro retrospectivo — Sprint do Módulo de Compras

## Objetivo

Transformar o catálogo RetroGames em uma loja, permitindo cadastro de clientes, organização de itens em um carrinho, finalização de compras e consulta dos pedidos realizados.

Este documento foi elaborado retrospectivamente a partir do desafio acadêmico, do código presente na branch `main`, dos testes versionados e do histórico de commits. O GitHub Projects foi organizado após a implementação; portanto, este registro não representa um quadro acompanhado desde o primeiro dia.

## Escopo previsto

A versão básica do desafio contempla:

- **C01 — Cadastro de cliente**
- **C02 — Menu conforme perfil de usuário**
- **C03 — Carrinho de compras**
- **C04 — Finalização da compra**
- **C05 — Meus pedidos**

## Evidências por requisito

### C01 — Cadastro de cliente

**Implementação encontrada:**
- Endpoint de cadastro em `RetroGames.WebApi/Controllers/AutenticacaoController.cs`.
- Validação de nome, e-mail e senha em `RetroGames.WebApi/Validators/CadastroClienteRequestValidator.cs`.
- Criação de usuário com perfil Cliente e hash de senha em `RetroGames.Services/Implementations/AutenticacaoService.cs`.
- Formulário de cadastro em `retrogames.web/src/pages/Autenticacao/Cadastro.jsx`.
- Sessão por cookie criada após cadastro.

**Resultado da inspeção:** implementação presente no código. Não foram encontrados testes automatizados específicos de cadastro/autenticação no arquivo de testes atual.

### C02 — Menu conforme perfil de usuário

**Implementação encontrada:**
- O contexto de autenticação mantém os dados do usuário e expõe o perfil e a propriedade `ehAdministrador`.
- Para usuários autenticados, o layout apresenta Carrinho e Meus pedidos.
- O layout não apresenta entrada de Administração para o cliente.

**Resultado da inspeção:** os critérios específicos do desafio para o menu do cliente estão atendidos: Carrinho e Meus pedidos são apresentados, e Administração não aparece. O enunciado C02 não exige explicitamente a criação de uma área administrativa visível no frontend. A Issue [#2](https://github.com/TheTiefling/RetroGames/issues/2) registra a análise e foi concluída.

### C03 — Carrinho de compras

**Implementação encontrada:**
- Estado do carrinho em React Context.
- Persistência no `localStorage`.
- Adição, alteração de quantidade e remoção de itens.
- Validação local de quantidade e estoque.
- Tela de carrinho com total e ação de finalização.

**Resultado da inspeção:** implementação presente. O servidor faz nova validação de preço e estoque na finalização; os valores armazenados no navegador não são a fonte de autoridade da compra.

### C04 — Finalização da compra

**Implementação encontrada:**
- Endpoint protegido por autenticação em `RetroGames.WebApi/Controllers/PedidoController.cs`.
- Validação de pedido e quantidades em `RetroGames.WebApi/Validators/PedidoRequestValidator.cs`.
- Verificação de jogo ativo e estoque, cálculo do total pelo preço consultado no banco, situação inicial Pendente e data UTC em `RetroGames.Services/Implementations/PedidoService.cs`.
- Uso de `TransactionScope` para agrupar baixa de estoque, criação do pedido e gravação dos itens.
- Erros de negócio 110 (jogo indisponível) e 111 (estoque insuficiente) em `RetroGames.Services/BusinessErrors.cs`.
- Testes unitários para caminhos de sucesso e falha do serviço.

**Resultado da inspeção:** implementação presente no código. Os testes unitários simulam os repositórios; eles não substituem um teste de integração com MySQL para comprovar comportamento transacional real em todas as falhas.

### C05 — Meus pedidos

**Implementação encontrada:**
- Endpoint autenticado `GET /api/Pedido/meus`.
- Consulta de pedidos filtrada pelo identificador do usuário autenticado e ordenada do mais recente para o mais antigo.
- Exibição de data, situação, total e itens em `retrogames.web/src/pages/Compras/MeusPedidos.jsx`.

**Resultado da inspeção:** implementação presente no código e vinculada ao usuário da sessão.

## Testes e validações

O arquivo `RetroGames.WebApi.UnitTests/UnitTest1.cs` contém 10 testes automatizados:
- 8 testes de `PedidoService`, incluindo sucesso, jogo indisponível, estoque insuficiente, falha na baixa condicional, quantidade inválida, lista vazia e consulta dos pedidos do usuário.
- 2 testes do validador do pedido, cobrindo quantidade acima de dez e pedido sem itens.

O histórico de trabalho do projeto registra builds de backend e frontend aprovados e o usuário relatou o teste manual do fluxo cadastro → carrinho → compra → Meus pedidos. Esta documentação não representa uma nova execução desses comandos.

## Commits relacionados

- [12c39d0 — Implementa módulo de compras e fluxo de autenticação](https://github.com/TheTiefling/RetroGames/commit/12c39d030c0bfac67ba42fad2cb8db12b5ea612b)
- [ba2dfa1 — Adiciona lista de desejos](https://github.com/TheTiefling/RetroGames/commit/ba2dfa104fd292fdf06b4bd2a707132a18aec900)

## Melhoria adicional — Lista de Desejos

A Lista de Desejos foi desenvolvida depois do escopo básico de compras e deve ser apresentada como melhoria adicional, não como requisito C01–C05.

**Funcionalidades encontradas:**
- Adicionar/remover jogos pela interface do catálogo e detalhes.
- Página própria para consultar os jogos salvos.
- Contador no menu.
- Prevenção de duplicidade.
- Persistência via `localStorage`.

**Limite técnico:** os dados ficam no navegador utilizado; não há sincronização entre dispositivos ou navegadores, nem persistência no servidor.

A documentação funcional está em [FUNCIONALIDADE_LISTA_DE_DESEJOS.md](FUNCIONALIDADE_LISTA_DE_DESEJOS.md). O build de produção do frontend foi reportado como aprovado. O teste manual completo desta melhoria ainda precisa ser confirmado.

## Situação do encerramento

Os requisitos C01 a C05 foram registrados em Issues e marcados como concluídos após a conferência do escopo e do código. A revisão retrospectiva da Sprint também foi registrada na [Issue #7](https://github.com/TheTiefling/RetroGames/issues/7).

Permanecem somente verificações que dependem de interação fora desta integração:

1. **Teste manual da Lista de Desejos:** confirmar no navegador adicionar um jogo, recarregar a página, remover um jogo e limpar a lista. A implementação e o build foram verificados por registros anteriores, mas não foi possível executar esse teste de interface nesta auditoria. A [Issue #6](https://github.com/TheTiefling/RetroGames/issues/6) permanece aberta até essa confirmação.
2. **GitHub Projects:** as Issues #1 a #7 foram criadas no repositório, mas ainda precisam ser adicionadas ao quadro Projects v2 pela interface do GitHub. A integração disponível nesta conversa não oferece operação para adicionar itens a esse quadro.
3. **Acesso do professor:** o quadro e o repositório privado precisam receber permissões de leitura separadamente. A conta/usuário GitHub do professor não foi informado e não há, nesta integração, operação para enviar convites de colaborador. Não tornar o repositório público como alternativa.

