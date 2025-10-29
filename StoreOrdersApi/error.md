# Erros da API (StoreOrdersApi)

Este documento consolida os possíveis erros retornados pela API, o formato das respostas e dicas para tratamento no frontend.

## Formato Padrão de Erro
As respostas de erro seguem, em geral, o contrato abaixo:

```json
{
  "code": "ErrorCode",
  "message": "Descrição do erro",
  "details": "Detalhes adicionais (opcional)"
}
```

Contrato: `ErrorResponse` (`StoreOrdersApi.Contracts.ErrorResponse`)
- `code` (string): identificador categórico do erro.
- `message` (string): mensagem legível.
- `details` (string|null): detalhes técnicos; preenchido em desenvolvimento para alguns casos.

## Códigos e Situações

- 400 Bad Request
  - `ValidationError`: falha de validação (FluentValidation). Ex.: campos obrigatórios, formatos inválidos.
  - `InvalidArgument`: argumentos inválidos em endpoints. Ex.: paginação, status, descrição vazia, IDs vazios.
  - `InvalidOperation`: operação não permitida. Ex.: alterar/excluir pedido fechado, fechar pedido sem itens.
  - `EmailInUse`: e-mail já cadastrado no registro de gerente (`POST /auth/register-manager`).

- 401 Unauthorized
  - `Unauthorized`: ausência/expiração de token ou credenciais inválidas.
  - `InvalidCredentials`: login com e-mail/senha inválidos (`POST /auth/login`).

- 403 Forbidden
  - Quando a role não atende ao requisito (ex.: rotas que exigem `Manager`). Em geral retorna ProblemDetails do ASP.NET se não interceptado.

- 404 Not Found
  - `NotFound`: recurso inexistente. Ex.: pedido/cliente/vendedor/item não encontrado.

- 500 Internal Server Error
  - `ServerError`: erro inesperado no servidor. Em desenvolvimento, `details` pode trazer a mensagem técnica.

## Origens do Tratamento de Erros

- Middleware global (`Middleware/GlobalExceptionMiddleware.cs`):
  - Converte `ValidationException` → 400 `ValidationError`.
  - Converte `UnauthorizedAccessException` → 401 `Unauthorized`.
  - Captura demais exceções não tratadas → 500 `ServerError`.

- Controllers:
  - Retornam `ErrorResponse` para cenários conhecidos (400/404) com `InvalidArgument`, `InvalidOperation`, `NotFound`, etc.
  - Autenticação (`AuthController`):
    - `POST /auth/register-manager` → 400 `EmailInUse` se e-mail já estiver em uso.
    - `POST /auth/login` → 401 `InvalidCredentials` se e-mail/senha inválidos.

## Exemplos por Recurso

- Auth
  - 401 InvalidCredentials
    ```json
    { "code": "InvalidCredentials", "message": "Credenciais inválidas" }
    ```
  - 400 EmailInUse
    ```json
    { "code": "EmailInUse", "message": "Email já está em uso" }
    ```

- Pedidos (`/pedidos`)
  - 400 InvalidArgument (ex.: descrição vazia ao criar/atualizar)
    ```json
    { "code": "InvalidArgument", "message": "Descrição é obrigatória." }
    ```
  - 400 InvalidOperation (ex.: excluir pedido fechado)
    ```json
    { "code": "InvalidOperation", "message": "Não é possível excluir pedido com status 'Fechado'" }
    ```
  - 404 NotFound (ex.: pedido ou item não encontrado)
    ```json
    { "code": "NotFound", "message": "Pedido ou item não encontrado." }
    ```

- Clientes/Vendedores/Itens
  - 404 NotFound
    ```json
    { "code": "NotFound", "message": "Recurso não encontrado." }
    ```
  - 400 ValidationError / InvalidArgument
    ```json
    { "code": "ValidationError", "message": "Falha de validação", "details": "Campo: mensagem" }
    ```