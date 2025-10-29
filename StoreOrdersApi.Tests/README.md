# StoreOrdersApi.Tests

Suite de testes (xUnit) para a API StoreOrders (`StoreOrdersApi`). Inclui testes de unidade e de integração utilizando `Microsoft.AspNetCore.Mvc.Testing` e banco em memória (`EFCore InMemory`).

## Visão Geral
- Framework de testes: `xUnit`
- Alvo: `.NET 8` (`net8.0`)
- Cobertura: `coverlet.collector`
- Integração: `Microsoft.AspNetCore.Mvc.Testing`
- Banco de testes: `Microsoft.EntityFrameworkCore.InMemory`

## Estrutura
- `OrdersControllerIntegrationTests.cs`: testes de integração do controlador de pedidos
- `OrdersServiceTests.cs`: testes de unidade do serviço de pedidos
- `TestUtils.cs`: utilidades/helper para testes
- `UnitTest1.cs`: exemplo/smoke test

## Pré‑requisitos
- `.NET SDK 8.0+` instalado (verifique com `dotnet --version`)
- Sistema operacional: Windows, macOS ou Linux

## Como Rodar
Na raiz do repositório (ou dentro da pasta do projeto de testes):

- Executar todos os testes:
  - `dotnet test`
  - ou `dotnet test StoreOrdersApi.Tests/StoreOrdersApi.Tests.csproj -c Debug`

- Restaurar e compilar explicitamente (opcional):
  - `dotnet restore`
  - `dotnet build`
  - `dotnet test`

## Cobertura de Código
Com `coverlet.collector` já referenciado no projeto, você pode coletar cobertura em formato Cobertura:

- `dotnet test --collect:"XPlat Code Coverage"`

O relatório bruto é salvo em `TestResults/<guid>/coverage.cobertura.xml`.

Para gerar HTML localmente, instale o ReportGenerator (uma vez):
- `dotnet tool install -g dotnet-reportgenerator-globaltool`

E depois gere o relatório:
- `reportgenerator -reports:**/coverage.cobertura.xml -targetdir:coveragereport`
- Abra `coveragereport/index.html` no navegador.

## Executar Testes Específicos
Algumas maneiras de filtrar testes com `dotnet test`:
- Por nome do teste: `dotnet test --filter "Name~CloseOrder"`
- Por nome totalmente qualificado: `dotnet test --filter "FullyQualifiedName~OrdersServiceTests"`

Se você adicionar Traits/Categories, também pode filtrar por categoria, por exemplo:
- `dotnet test --filter "TestCategory=Integration"` (exige `[Trait("TestCategory", "Integration")]` nos testes)

## Notas sobre os Testes de Integração
- Os testes usam `WebApplicationFactory` (via `Microsoft.AspNetCore.Mvc.Testing`) para inicializar a API em ambiente de teste — não é necessário subir o backend manualmente.
- O banco de dados em memória (`EFCore InMemory`) é usado para isolar os cenários e facilitar a repetibilidade.
- Se você introduzir testes que dependem de dados, preferir o seed dentro do escopo do próprio teste/fixture.

## Dicas e Boas Práticas
- Mantenha testes de unidade rápidos e determinísticos, isolando dependências com fakes/mocks quando necessário.
- Para integração, foque em fluxos de API end‑to‑end, validando status codes e payloads.
- Nomeie testes com clareza, refletindo o comportamento esperado (Given/When/Then ajuda a padronizar).
- Evite dependências externas (rede, arquivos) — se inevitáveis, isole/abstraia e injete fakes.

## Solução de Problemas
- Erro de SDK/Target: confirme que o SDK é 8.0+ (`dotnet --info`).
- Conflitos/artefatos: apague `bin/` e `obj/` na pasta do projeto e rode novamente `dotnet restore && dotnet test`.
- Cobertura vazia: certifique‑se de usar `--collect:"XPlat Code Coverage"` e gere relatório com o `reportgenerator`.
- Intermitência: verifique uso de dados compartilhados ou ordem de execução — os testes devem ser independentes entre si.
