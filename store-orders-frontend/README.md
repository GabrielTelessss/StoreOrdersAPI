# Store Orders Frontend

Aplicação web em React para gerenciar clientes, vendedores, itens de catálogo e pedidos. Inclui autenticação via JWT, layout com navegação lateral, páginas protegidas e integração com a StoreOrders API.

## Visão Geral
- Gerencia entidades: `Clientes`, `Vendedores`, `Itens`, `Pedidos` e `Relatórios`
- Autenticação de gerente (login e registro) com token JWT
- Rotas protegidas com verificação de sessão
- UI responsiva e tema customizado em `src/styles/theme.css`

## Tecnologias
- `React 18` + `TypeScript`
- `Vite`
- `React Router`
- `Axios` (interceptors de JWT e tratamento 401)
- `Context API` para autenticação

## Requisitos
- Node.js 18+ e npm

## Instalação e Execução
- Instalar dependências: `npm install`
- Rodar em desenvolvimento: `npm run dev` (abre em `http://localhost:5173/`)
- Build de produção: `npm run build`

## Variáveis de Ambiente
- Criar o arquivo `.env` na raiz do frontend com:
  - `VITE_API_BASE_URL=http://localhost:5090`
- Se não setado, o cliente usa `http://localhost:5090` como padrão (ver `src/api/client.ts`).

## Estrutura de Pastas
- `src/api`: clientes Axios para cada recurso (`auth`, `customers`, `sellers`, `items`, `orders`)
- `src/pages`: páginas da aplicação (Login, Register, Dashboard, etc.)
- `src/routes`: definição de rotas e proteção
- `src/context`: provedor e hook de autenticação (`AuthProvider`, `useAuth`)
- `src/styles`: tema e utilitários CSS (`theme.css`)
- `src/components`: layout (Sidebar, Header) e UI (Button, Input, Table)

## Rotas e Páginas
- Públicas:
  - `/login`: autenticação de gerente
  - `/register`: cadastro de gerente e login automático
- Protegidas (exigem token):
  - `/` (Dashboard)
  - `/clientes`, `/clientes/:id`
  - `/vendedores`, `/vendedores/:id`
  - `/itens`, `/itens/:id`
  - `/pedidos`, `/pedidos/:id`
  - `/relatorios`

## Autenticação
- Armazena `token` no `localStorage`
- `axios` adiciona `Authorization: Bearer <token>` em cada requisição
- Em `401`, limpa sessão e redireciona para `/login`
- Endpoints de Auth usados:
  - `POST /auth/register-manager` (cria gerente e retorna JWT)
  - `POST /auth/login` (retorna JWT)
  - `GET /auth/me` (dados do usuário autenticado)

## Consumo de API
- Base URL: `import.meta.env.VITE_API_BASE_URL`
- Principais módulos:
  - `src/api/customers.ts`: listar, criar, obter, atualizar, excluir
  - `src/api/sellers.ts`: listar, criar, obter, atualizar, excluir
  - `src/api/items.ts`: listar, criar, obter, atualizar, excluir
  - `src/api/orders.ts`: criar pedido, listar, obter, atualizar, adicionar item, remover item, fechar pedido
  - `src/api/auth.ts`: login e registro

## UI e Tema
- Layout com `Sidebar` e `Header`.
- Utilitários em `theme.css` para botões, inputs, tabela e helpers de espaçamento.
- Páginas de Login/Registro com card centralizado e gradiente de fundo.

## Como Fazer (Passo a Passo)
- Criar gerente inicial:
  1. Acessar `/register`, preencher nome, email e senha
  2. App chama `POST /auth/register-manager` e salva o token
  3. Redireciona para `/`
- Logar:
  1. Acessar `/login`, informar credenciais
  2. App chama `POST /auth/login` e salva o token
  3. Rotas protegidas são liberadas
- Gerenciar clientes/vendedores/itens:
  - Listar, criar, editar e excluir nas respectivas páginas
- Pedidos:
  - Criar pedido vazio, adicionar itens do catálogo, remover itens e fechar pedido

## CORS e Headers
- O backend exige CORS com origem do frontend:
  - Atualize `WithOrigins` para incluir `http://localhost:5174`
- Requisições com `Authorization` e `application/json` disparam preflight (`OPTIONS`).

## Problemas Comuns
- `401 Unauthorized`: token ausente/expirado; refaça login
- `CORS blocked`: verifique origem no backend e `AllowAnyHeader/AllowAnyMethod`
- Porta errada: frontend em `5173`, backend em `5090`

## Testes
- Test runner: `Vitest` com ambiente `happy-dom`.
- Scripts:
  - `npm run test` — executa Vitest interativo
  - `npm run test:run` — executa a suíte em modo CI
  - `npm run test:watch` — assiste mudanças
  - `npm run test:ui` — UI do Vitest
  - `npm run test:coverage` — relatório de cobertura

### Configuração
- O ambiente de testes está definido em `vite.config.ts` com `environment: 'happy-dom'` e `setupFiles: './src/test/setup.ts'`.
- `setup.ts` configura `@testing-library/jest-dom` e mocks básicos (`localStorage`, `fetch`).
- Requisitos: Node.js 18+. Avisos de engine podem aparecer para Vite/Plugins, mas não afetam a execução dos testes.

### Como rodar
1. Instale as dependências: `npm install`
2. Rode a suíte: `npm run test:run`

