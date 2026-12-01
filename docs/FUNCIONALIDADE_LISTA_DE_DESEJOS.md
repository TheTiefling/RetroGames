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