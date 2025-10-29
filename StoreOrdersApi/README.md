# StoreOrders API (ASP.NET Core 8)

API para gestão de clientes, vendedores, itens de catálogo, pedidos e relatórios. Utiliza autenticação JWT, versionamento de API, Swagger, logging com Serilog e EF Core InMemory.

## Visão Geral
- Recursos: `Clientes`, `Vendedores`, `Itens`, `Pedidos`, `Relatórios`, `Auth`
- Autenticação via `Bearer JWT`
- Documentação interativa: `Swagger` em `/swagger`
- Versionamento via header `x-api-version` (padrão `1.0` quando não informado)
- Banco de dados InMemory (dados não persistem entre execuções)

## Tecnologias
- `.NET 8`
- `ASP.NET Core`
- `Entity Framework Core InMemory`
- `Serilog`
- `JWT` (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- `FluentValidation`
- `Swashbuckle` + Annotations + Examples
- `API Versioning`
- `QuestPDF` (relatórios PDF)

## Execução
- Requisitos: `.NET SDK 8.0`
- Entrar na pasta `StoreOrdersApi` e executar:
  - `dotnet restore`
  - `dotnet run`
- URLs padrão (ver `Properties/launchSettings.json`):
  - HTTP: `http://localhost:5090`
  - HTTPS: `https://localhost:7110`
  - Swagger: `http://localhost:5090/swagger`

## Configuração de JWT
Defina as chaves em `appsettings.json` ou variáveis de ambiente:

```json
{
  "Jwt": {
    "Issuer": "StoreOrders",
    "Audience": "StoreOrdersFrontend",
    "Key": "chave-secreta-robusta-aqui"
  }
}
```

Sem uma `Key` válida, o login/registro não conseguirá assinar tokens corretamente.

## CORS
O projeto registra a política `FrontendPolicy` em `Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});
...
app.UseCors("FrontendPolicy");
```

- Atualize `WithOrigins` para incluir a porta do seu frontend (ex.: `http://localhost:5173`).
- Requisições com `Authorization` e `application/json` acionam preflight (`OPTIONS`).

## Pipeline e Middleware
- `Serilog` (request logging)
- `GlobalExceptionMiddleware` para respostas de erro padronizadas
- `ProblemDetails` habilitado
- `UseAuthentication` e `UseAuthorization` antes de `MapControllers`

## Versionamento de API
- Header: `x-api-version`
- Padrão: `1.0` quando não especificado (config em `Program.cs`)

## Endpoints Principais

### Auth (`/auth`)
- `POST /auth/register-manager` → cria um gerente e retorna `{ token, expiresAt }`
- `POST /auth/login` → autentica e retorna `{ token, expiresAt }`
- `GET /auth/me` → dados do usuário autenticado `{ nome, email, role }`

### Clientes (`/clientes`)
- `GET /clientes` → lista clientes
- `GET /clientes/{id}` → detalhes
- `POST /clientes` → cria
- `PUT /clientes/{id}` → atualiza
- `DELETE /clientes/{id}` → exclui

### Vendedores (`/vendedores`)
- `GET /vendedores` → lista
- `GET /vendedores/{id}` → detalhes
- `POST /vendedores` → cria
- `PUT /vendedores/{id}` → atualiza
- `DELETE /vendedores/{id}` → exclui

### Itens (`/itens`)
- `GET /itens` → lista
- `GET /itens/{id}` → detalhes
- `POST /itens` → cria
- `PUT /itens/{id}` → atualiza
- `DELETE /itens/{id}` → exclui

### Pedidos (`/pedidos`)
- `POST /pedidos` → cria pedido (pode vincular cliente/vendedor)
- `GET /pedidos` → lista com paginação/filtros
- `GET /pedidos/{id}` → detalhes (com itens)
- `PUT /pedidos/{id}` → atualiza dados (descrição, vínculos)
- `DELETE /pedidos/{id}` → exclui o pedido (apenas Manager)
- `POST /pedidos/{id}/itens/catalogo` → adiciona item de catálogo ao pedido
- `PUT /pedidos/{id}/itens/{itemId}` → atualiza um item do pedido
- `DELETE /pedidos/{id}/itens/{itemId}` → remove item do pedido
- `POST /pedidos/{id}/fechar` → fecha o pedido


### Relatórios (`/relatorios`)
- `GET /relatorios/vendas?dataInicio&dataFim&status&formato` → CSV ou PDF por vendedor
  - `status`: `Open` ou `Closed`
  - `formato`: `csv` ou `pdf`

## Regras de Negócio (Pedidos)
- Status e fechamento
  - Todo pedido inicia com status `Aberto`.
  - Pedido `Fechado` não pode ser reaberto.
  - Um pedido só pode ser fechado se possuir pelo menos um item.
  - Fechamento é feito por `POST /pedidos/{id}/fechar` e retorna `400 InvalidOperation` se não houver itens.

- Edição de pedido (descrição, cliente, vendedor)
  - Não é permitido alterar descrição, cliente ou vendedor quando o pedido está `Fechado` (`400 InvalidOperation`).
  - Ao criar com corpo (`POST /pedidos`), `descricao`, `clienteId` e `vendedorId` são obrigatórios (`400 InvalidArgument`).
  - `PUT /pedidos/{id}` retorna `404 NotFound` se `clienteId` ou `vendedorId` informados não existirem.
  - `descricao` não pode ser vazia (`400 InvalidArgument`).

- Itens do pedido
  - Não é permitido adicionar, remover ou atualizar itens quando o pedido está `Fechado` (`400 InvalidOperation`).
  - Adição de item é feita a partir do catálogo: `POST /pedidos/{id}/itens/catalogo` (usa snapshot de `nome` e `precoUnitario` no momento da inclusão).
  - Validações de item: `nome` obrigatório, `precoUnitario > 0`, `quantidade > 0` (`400 InvalidArgument`).
  - Remoção/atualização retorna `404 NotFound` se o item não existir no pedido.

- Exclusão de pedido
  - Não é permitido excluir pedido `Fechado` (`400 InvalidOperation`).

- Regras relacionadas ao catálogo
  - Não é permitido excluir um item de catálogo que esteja vinculado a pedidos `Fechados` (a verificação é feita por snapshot do nome) — retorna `400 ItemLinkedToClosedOrders`.

## Operação x Status permitido (Pedidos)
- Criar pedido (`POST /pedidos`): permitido (status inicial `Aberto`).
- Atualizar detalhes (`PUT /pedidos/{id}`): permitido apenas quando `Aberto`; negado quando `Fechado` (`400 InvalidOperation`).
- Adicionar item (`POST /pedidos/{id}/itens/catalogo`): permitido apenas quando `Aberto`; negado quando `Fechado` (`400 InvalidOperation`).
- Atualizar item (`PUT /pedidos/{id}/itens/{itemId}`): permitido apenas quando `Aberto`; negado quando `Fechado` (`400 InvalidOperation`).
- Remover item (`DELETE /pedidos/{id}/itens/{itemId}`): permitido apenas quando `Aberto`; negado quando `Fechado` (`400 InvalidOperation`).
- Fechar pedido (`POST /pedidos/{id}/fechar`): permitido quando `Aberto` e com ≥ 1 item; negado se sem itens (`400 InvalidOperation`).
- Excluir pedido (`DELETE /pedidos/{id}`): apenas `Manager` e somente quando `Aberto`; negado quando `Fechado` (`400 InvalidOperation`).
- Listar/Obter (`GET /pedidos`, `GET /pedidos/{id}`): permitido (requer autenticação).

## Exemplos de Payload/Response (Pedidos)

### Fechar pedido
- Requisição: `POST /pedidos/{id}/fechar`
- Sucesso 200 (exemplo):
```json
{
  "id": "8f8e7a19-2ce0-4f8f-9b6c-9b7a0c9a9a11",
  "criadoEm": "2024-05-10T14:21:00Z",
  "status": "Fechado",
  "itens": [
    { "id": "...", "nome": "Produto A", "precoUnitario": 12.5, "quantidade": 2 }
  ],
  "valorTotal": 25.0,
  "descricao": "Observações",
  "clienteId": "...",
  "clienteNome": "Cliente X",
  "vendedorId": "...",
  "vendedorNome": "Vendedor Y"
}
```
- Erro 400 (sem itens):
```json
{ "code": "InvalidOperation", "message": "Um pedido só pode ser fechado com ao menos um produto." }
```

### Adicionar item do catálogo
- Requisição: `POST /pedidos/{id}/itens/catalogo`
```json
{ "itemId": "00000000-0000-0000-0000-000000000123", "quantidade": 2 }
```
- Sucesso 200: retorna `PedidoDto` atualizado (estrutura igual ao exemplo acima; `status` segue "Aberto" enquanto não fechado).
- Erros comuns:
  - 404 NotFound (pedido ou item inexistente)
  - 400 InvalidArgument (ex.: `quantidade <= 0`)
  - 400 InvalidOperation (pedido `Fechado`)

### Atualizar item do pedido
- Requisição: `PUT /pedidos/{id}/itens/{itemId}`
```json
{ "nome": "Produto A", "precoUnitario": 15.0, "quantidade": 3 }
```
- Sucesso 200: retorna `PedidoDto` atualizado.
- Erros comuns:
  - 404 NotFound (pedido ou item inexistente)
  - 400 InvalidArgument (nome vazio, preço ≤ 0, quantidade ≤ 0)
  - 400 InvalidOperation (pedido `Fechado`)

### Remover item do pedido
- Requisição: `DELETE /pedidos/{id}/itens/{itemId}`
- Sucesso 200: retorna `PedidoDto` atualizado (item removido).
- Erros comuns:
  - 404 NotFound (pedido ou item inexistente)
  - 400 InvalidOperation (pedido `Fechado`)

### Atualizar detalhes do pedido
- Requisição: `PUT /pedidos/{id}`
```json
{ "descricao": "Observações do pedido", "clienteId": "...", "vendedorId": "..." }
```
- Sucesso 200: retorna `PedidoDto` atualizado.
- Erros comuns:
  - 404 NotFound (pedido/cliente/vendedor inexistente)
  - 400 InvalidArgument (descrição vazia)
  - 400 InvalidOperation (pedido `Fechado`)

## Banco de Dados
- Provider `InMemory` configurado em `Program.cs`
- Interceptador de auditoria (`AuditSaveChangesInterceptor`) registra metadados
- Dados se perdem ao reiniciar a aplicação (sem persistência)

## Swagger
- UI em `/swagger`
- Anotações e exemplos configurados (Swashbuckle)

## Erros Comuns
Para documentação completa de erros, códigos e exemplos de resposta, consulte: **[error.md](./error.md)**

Principais cenários:
- `401 Unauthorized`: faltou/expirou `Bearer`; autentique novamente
- `CORS blocked`: origem do frontend não está na política `FrontendPolicy`
- `400 Bad Request`: falha de validação (FluentValidation) ou dados inválidos
- `404 Not Found`: recurso inexistente
- `403 Forbidden`: usuário sem permissão para a operação (role insuficiente)

## Testes
- Projeto `StoreOrdersApi.Tests` com unit/integration
- Executar: `dotnet test`

## Como Fazer (Passo a Passo)
- Criar gerente inicial:
  1. `POST /auth/register-manager` com `{ name, email, password }`
  2. Usar `token` retornado como `Authorization: Bearer <token>`
- Autenticar:
  1. `POST /auth/login` com `{ email, password }`
  2. Reutilizar `token` nas próximas requisições
- Habilitar CORS para o frontend:
  1. Ajustar `WithOrigins` para `http://localhost:5173`
  2. Garantir `AllowAnyHeader` e `AllowAnyMethod`
