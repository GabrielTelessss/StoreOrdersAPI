using System.Collections.Generic;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace StoreOrdersApi.Infrastructure;

public class SwaggerTagsOrderFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        // Define explicit tag order: Customers, Sellers, Orders, Items, Reports
        swaggerDoc.Tags = new List<OpenApiTag>
        {
            new OpenApiTag { Name = "Auth", Description = "Autenticação e autorização." },
            new OpenApiTag { Name = "Customers", Description = "Gerenciamento de clientes: cadastro, consulta e listagem." },
            new OpenApiTag { Name = "Sellers", Description = "Gerenciamento de vendedores: cadastro, consulta e listagem." },
            new OpenApiTag { Name = "Items", Description = "Catálogo de itens/produtos: CRUD para itens." },
            new OpenApiTag { Name = "Orders", Description = "Gerenciamento de pedidos: criação, itens e atualizações." },
            new OpenApiTag { Name = "Reports", Description = "Relatórios de vendas e análises: CSV e PDF." }
        };
    }
}