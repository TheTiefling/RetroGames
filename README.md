# RetroGames

Sistema acadêmico de catálogo e loja de jogos retrô — .NET 10, React/Vite, Bootstrap e MySQL.

A versão completa reúne catálogo, autenticação, compras, pedidos e administração. Além da desativação lógica exigida para preservar o histórico, a administração oferece reativação e exclusão permanente protegida: jogos que já aparecem em pedidos não podem ser removidos (HTTP 409, código 114).

## Requisitos locais

- .NET SDK 10.
- Node.js 20.19+ ou 22.12+ (incluindo versões 24 e 26), conforme os requisitos do Vite 8.
- MySQL 8 acessível pelo ambiente da API.
- Git.

## 1. Banco de dados

Na raiz do repositório, o caminho mais direto é executar o script consolidado. Ele cria a estrutura, tabelas de compras, dados de catálogo e normaliza `utf8mb4`, sem `DROP` e sem apagar registros existentes:

```bash
mysql --default-character-set=utf8mb4 -h HOST -P PORT -u USUARIO -p < database/00_instalacao_completa.sql
```

Os scripts separados também permanecem disponíveis para auditoria e execução por etapa, nesta ordem: `01_criar_banco.sql`, `02_modulo_compras.sql`, `03_dados_iniciais.sql` e `04_utf8mb4.sql`.

Para conferir as quantidades e os dois cenários de catálogo exigidos (jogo inativo e jogo com estoque zero):

```bash
mysql --default-character-set=utf8mb4 -h HOST -P PORT -u USUARIO -p < database/05_verificar_dados.sql
```

`HOST`, `PORT` e `USUARIO` devem refletir o MySQL disponível. Em ambiente local, a porta padrão costuma ser 3306; em laboratório ou universidade, utilize o host/porta fornecidos pelo ambiente. Não coloque credenciais reais em arquivos versionados.

O seed cria condições, perfis, seis plataformas, oito gêneros e 23 jogos de exemplo, incluindo jogo inativo e jogo com estoque zero. Não cria usuário administrativo: a API o inicializa usando as variáveis do `.env`.

## 2. Configuração da API

Copie o exemplo e edite os valores:

```bash
cp .env.example .env
```

Ajuste `ConnectionStrings__Default` com o host, porta, nome do banco, usuário, senha e `Character Set=utf8mb4`. Defina `AdminInicial__Email`, `AdminInicial__Senha` e, opcionalmente, `AdminInicial__Nome`. Use uma senha forte. O `.env` já é ignorado pelo Git.

A partir da raiz:

```bash
dotnet restore RetroGames.slnx
dotnet test RetroGames.slnx
dotnet run --project RetroGames.WebApi/RetroGames.WebApi.csproj
```

A configuração de desenvolvimento inicia a API em `http://localhost:5080`; Swagger/OpenAPI fica disponível em `http://localhost:5080/swagger` enquanto `ASPNETCORE_ENVIRONMENT=Development`.

## 3. Frontend

Em outro terminal:

```bash
cd retrogames.web
npm ci
npm run lint
npm run build
npm run dev
```

O site fica em `http://localhost:5173`. O proxy Vite encaminha `/api` para `http://localhost:5080`.

## 4. Linux da universidade

Não é necessário `sudo` para compilar ou executar a aplicação, desde que o SDK .NET, Node e cliente MySQL estejam disponíveis e a conexão ao banco esteja autorizada. Configure `.env` com o endpoint MySQL fornecido para o ambiente e rode os mesmos comandos acima. Se o servidor MySQL estiver fora do computador, não altere o host para `localhost`.

Para facilitar a validação de ambiente Linux:

```bash
chmod +x scripts/validar-linux.sh
./scripts/validar-linux.sh
```

O script restaura e testa a solução .NET, instala dependências do frontend com `npm ci` e executa lint e build. Ele não cria banco, não altera `.env` e não executa SQL.

## 5. Fluxos para validar manualmente

1. Entrar como Administrador: conferir menu Administração, listar jogos ativos/inativos, criar/editar/desativar e reativar jogo, manter plataformas e gêneros, listar pedidos, filtrar e alterar situação. A exclusão permanente é permitida somente para jogos sem itens de pedido associados (HTTP 409, código 114 quando houver histórico).
2. Entrar como Cliente: consultar catálogo, cadastrar/entrar, adicionar jogo disponível ao carrinho, finalizar pedido e consultar Meus pedidos/detalhe.
3. Confirmar segurança: cliente não acessa `/admin`; API retorna 403 em operações administrativas; cliente não abre pedido de outro usuário (403, código 113).
4. Confirmar regras de negócio: pedido sem item ou quantidade inválida; jogo inativo/inexistente (110); estoque insuficiente (111); pedido inexistente (109); situação inexistente (112); gênero duplicado (107); gênero com jogo (108); jogo associado a pedido não pode ser excluído permanentemente (114).
5. Conferir acentos no catálogo, formulários e mensagens de erro; testar viewport 360 px e 1366 px.

## 6. Operações adicionais de jogos

- `DELETE /api/Jogo/{id}` mantém o comportamento previsto na especificação: desativação lógica (`st_ativo = 0`), preservando o registro e o histórico.
- `PUT /api/Jogo/{id}/ativar` reativa um jogo previamente desativado.
- `DELETE /api/Jogo/{id}/excluir` realiza exclusão permanente somente quando não existem itens de pedido associados. Se houver histórico, retorna HTTP 409 com o código 114 (`JOGO_POSSUI_PEDIDOS`). A operação remove os vínculos com gêneros e a exclusão é protegida por transação e pelas chaves estrangeiras.

## 7. Integração contínua

O workflow `.github/workflows/ci.yml` executa, em pushes para `main` e em pull requests, `dotnet restore`, `dotnet test`, `npm ci`, `npm run lint` e `npm run build`.

## 8. Documentação

- `AGENTS.md`: contratos e padrões obrigatórios do repositório.
- `docs/ESPECIFICACAO_TECNICA.md`: tabelas, regras, endpoints, erros e rastreabilidade de C01–C08.
- `database/`: scripts SQL reexecutáveis e não destrutivos.

**Importante:** build e teste unitário não substituem teste integrado com o MySQL real nem validação no Linux onde a apresentação será executada.
