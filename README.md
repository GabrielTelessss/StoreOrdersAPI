# Store Orders System

Sistema completo de gerenciamento de pedidos com API REST em .NET 8 e frontend em React + TypeScript.

## 📋 Visão Geral

Este projeto implementa um sistema de pedidos para loja, permitindo:
- Gestão de clientes, vendedores e catálogo de produtos
- Criação e gerenciamento de pedidos
- Controle de status e itens dos pedidos
- Relatórios de vendas
- Interface web responsiva

## 🏗️ Arquitetura

```
├── StoreOrdersApi/          # API REST (.NET 8)
├── store-orders-frontend/   # Frontend (React + TypeScript)
└── StoreOrdersApi.Tests/    # Testes da API
```

## 🚀 Quick Start

### Pré-requisitos
- .NET 8 SDK
- Node.js 18+
- SQL Server ou SQLite

### Backend (API)
```bash
cd StoreOrdersApi
dotnet restore
dotnet run
```
API disponível em: `http://localhost:5000`
Swagger: `http://localhost:5000/swagger`

### Frontend
```bash
cd store-orders-frontend
npm install
npm run dev
```
Interface disponível em: `http://localhost:5173`

## 📚 Documentação

- **[API Documentation](./StoreOrdersApi/README.md)** - Endpoints, regras de negócio, exemplos
- **[Frontend Documentation](./store-orders-frontend/README.md)** - Componentes, rotas, configuração
- **[Tests Documentation](./StoreOrdersApi.Tests/README.md)** - Testes unitários e de integração
- **[Error Handling](./StoreOrdersApi/error.md)** - Possíveis erros retornados pela API

## 🔧 Configuração

### Variáveis de Ambiente

**Backend (.env ou appsettings.json):**
```json
{
  "Jwt": {
    "Key": "sua-chave-secreta-aqui",
    "Issuer": "StoreOrdersApi",
    "Audience": "StoreOrdersApi"
  }
}
```

**Frontend (.env):**
```
VITE_API_BASE_URL=http://localhost:5000
```

## 🧪 Testes

```bash
cd StoreOrdersApi.Tests
dotnet test
```

## 🚀 Deploy

### Opções de Hospedagem Gratuita

**Backend:**
- Render (recomendado)
- Railway
- Fly.io

**Frontend:**
- Vercel (recomendado)
- Netlify
- GitHub Pages

### Configuração para Produção

1. **Backend:** Configure CORS para domínio do frontend
2. **Frontend:** Configure `VITE_API_BASE_URL` para URL da API em produção
3. **Swagger:** Habilitado em produção para demonstração

## 🛠️ Tecnologias

**Backend:**
- .NET 8, ASP.NET Core
- Entity Framework Core
- FluentValidation
- JWT Authentication
- Swagger/OpenAPI

**Frontend:**
- React 18, TypeScript
- Vite, TailwindCSS
- React Router, React Hook Form
- Axios, React Query

**Testes:**
- xUnit, FluentAssertions
- Microsoft.AspNetCore.Mvc.Testing

## 📄 Licença

Este projeto foi desenvolvido como demonstração técnica.

## 👨‍💻 Autor

Gabriel - [GitHub](https://github.com/GabrielTelessss)
