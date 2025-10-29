using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreOrdersApi.Application;
using StoreOrdersApi.Contracts;
using StoreOrdersApi.Domain;
using StoreOrdersApi.Infrastructure.Data;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;
using Swashbuckle.AspNetCore.Filters;

namespace StoreOrdersApi.Controllers;

[ApiController]
[Route("pedidos")]
[Produces("application/json")]
[ApiExplorerSettings(GroupName = "Orders")]
[ApiVersion("1.0")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly OrdersService _service;
    private readonly AppDbContext _db;

    public OrdersController(OrdersService service, AppDbContext db)
    {
        _service = service;
        _db = db;
    }

    private static string MapStatus(OrderStatus status) => status == OrderStatus.Open ? "Aberto" : "Fechado";
    private static PedidoItemDto MapItem(OrderItem i) => new()
    {
        Id = i.Id,
        Nome = i.Name,
        PrecoUnitario = i.UnitPrice,
        Quantidade = i.Quantity
    };
    private static PedidoDto Map(Order o) => new()
    {
        Id = o.Id,
        CriadoEm = o.CriadoEm,
        Status = MapStatus(o.Status),
        Itens = o.Items.Select(MapItem).ToList(),
        ValorTotal = o.Items.Sum(x => x.UnitPrice * x.Quantity),
        Descricao = o.Description,
        ClienteId = o.CustomerId,
        ClienteNome = o.Customer?.Name,
        VendedorId = o.SellerId,
        VendedorNome = o.Seller?.Name
    };

    /// <summary>
    /// Iniciar um novo pedido.
    /// </summary>
    /// <remarks>
    /// Envie corpo para abrir com descrição/cliente/vendedor; sem corpo cria vazio.
    /// </remarks>
    [HttpPost]
    [SwaggerOperation(Summary = "Inicia um novo pedido", Description = "Cria um pedido vazio ou com descrição e associações.")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PedidoDto>> Create([FromBody] CreateOrderRequest? request)
    {
        Order order;
        try
        {
            if (request is null)
            {
                order = await _service.CreateOrderAsync();
            }
            else
            {
                if (string.IsNullOrWhiteSpace(request.Descricao))
                    return BadRequest(new ErrorResponse { Code = "InvalidArgument", Message = "Descrição é obrigatória." });

                Guid clienteId;
                Guid vendedorId;

                if (request.ClienteId == Guid.Empty || request.VendedorId == Guid.Empty)
                {
                    return BadRequest(new ErrorResponse { Code = "InvalidArgument", Message = "ClienteId e VendedorId são obrigatórios." });
                }

                clienteId = request.ClienteId;
                vendedorId = request.VendedorId;

                order = await _service.CreateOrderAsync(request.Descricao, clienteId, vendedorId);
            }
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse { Code = "NotFound", Message = ex.Message });
        }

        var dto = Map(order);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, dto);
    }

    // Helpers para listagem
    private static bool TryParseStatus(string? raw, out OrderStatus status)
    {
        if (string.IsNullOrWhiteSpace(raw)) { status = default; return false; }
        switch (raw.Trim().ToLowerInvariant())
        {
            case "open":
            case "aberto":
                status = OrderStatus.Open; return true;
            case "closed":
            case "fechado":
                status = OrderStatus.Closed; return true;
            default:
                status = default; return false;
        }
    }

    /// <summary>
    /// Listar os pedidos com paginação e filtro por status.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    /// GET /pedidos?status=Aberto&amp;page=1&amp;pageSize=10
    /// </remarks>
    [HttpGet]
    [SwaggerOperation(Summary = "Lista pedidos com paginação", Description = "Filtra por status 'Aberto' ou 'Fechado'.")]
    [ProducesResponseType(typeof(ListaPaginada<PedidoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ListaPaginada<PedidoDto>>> List([FromQuery(Name = "status")] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page <= 0 || pageSize <= 0)
            return BadRequest(new ErrorResponse { Code = "InvalidPagination", Message = "Parâmetros de paginação inválidos." });
        if (!string.IsNullOrWhiteSpace(status) && !TryParseStatus(status, out var parsed))
            return BadRequest(new ErrorResponse { Code = "InvalidStatus", Message = "Valor de status inválido. Use 'Aberto' ou 'Fechado'." });
    
        OrderStatus? filter = null;
        if (TryParseStatus(status, out var parsed2)) filter = parsed2;
    
        var (items, total) = await _service.ListOrdersAsync(filter, page, pageSize);
        var dtos = items.Select(Map).ToList();
        return Ok(new ListaPaginada<PedidoDto>{ Itens = dtos, Total = total, Pagina = page, TamanhoPagina = pageSize });
    }

    /// <summary>
    /// Obter um pedido e seus produtos pelo ID.
    /// </summary>
    /// <remarks>
    /// Retorna 404 se o pedido não existir.
    /// </remarks>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(Summary = "Obtém pedido por ID", Description = "Retorna o pedido com itens.")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(StoreOrdersApi.Infrastructure.SwaggerExamples.PedidoDtoExample))]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> GetById([FromRoute] Guid id)
    {
        var order = await _service.GetOrderAsync(id);
        if (order is null)
            return NotFound(new ErrorResponse { Code = "NotFound", Message = "Pedido não encontrado." });
        return Ok(Map(order));
    }

    /// <summary>
    /// Atualizar dados do pedido (descrição, cliente, vendedor).
    /// </summary>
    /// <remarks>
    /// Exemplo de requisição:
    ///
    /// {
    ///   "descricao": "Observações do pedido",
    ///   "clienteId": "00000000-0000-0000-0000-000000000001",
    ///   "vendedorId": "00000000-0000-0000-0000-000000000002"
    /// }
    /// 
    /// Possíveis erros:
    /// - 404 NotFound: Pedido/Cliente/Vendedor não encontrado
    /// - 400 BadRequest: Argumentos inválidos (ex.: descrição vazia) ou pedido com status 'Fechado'
    /// </remarks>
    [HttpPut("{id:guid}")]
    [SwaggerOperation(Summary = "Atualiza dados do pedido", Description = "Permite alterar descrição, cliente e vendedor do pedido por ID. Não altera status.")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> UpdateOrder([FromRoute] Guid id, [FromBody] UpdateOrderDetailsRequest request)
    {
        try
        {
            var order = await _service.UpdateDetailsAsync(id, request.Descricao, request.ClienteId, request.VendedorId);
            return Ok(Map(order));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse { Code = "NotFound", Message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse { Code = "InvalidArgument", Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ErrorResponse { Code = "InvalidOperation", Message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Manager")]
    [SwaggerOperation(
        Summary = "Exclui um pedido pelo ID",
        Description = "Exclui o pedido se o status não for 'Fechado'. Itens associados são removidos juntos.",
        Tags = new[] { "Orders" }
    )]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteById(Guid id)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null)
        {
            return NotFound(new ErrorResponse
            {
                Code = "NotFound",
                Message = "Pedido não encontrado"
            });
        }
    
        if (order.Status == OrderStatus.Closed)
        {
            return BadRequest(new ErrorResponse
            {
                Code = "InvalidOperation",
                Message = "Não é possível excluir pedido com status 'Fechado'"
            });
        }
    
        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:guid}/itens/catalogo")]
    [SwaggerOperation(Summary = "Adiciona item do catálogo", Description = "Adiciona um item preexistente por ID do catálogo com quantidade.")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> AddCatalogItem([FromRoute] Guid id, [FromBody] AddCatalogItemToOrderRequest request)
    {
        try
        {
            var order = await _service.AddItemFromCatalogAsync(id, request.ItemId, request.Quantity);
            return Ok(Map(order));
        }
        catch (KeyNotFoundException ex)
        {
            var message = ex.Message.Contains("Item") ? "Item de catálogo não encontrado." : "Pedido não encontrado.";
            return NotFound(new ErrorResponse { Code = "NotFound", Message = message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse { Code = "InvalidArgument", Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ErrorResponse { Code = "InvalidOperation", Message = ex.Message });
        }
    }

    /// <summary>
    /// Atualizar um item do pedido.
    /// </summary>
    /// <remarks>
    /// Exemplo de requisição:
    ///
    /// {
    ///   "nome": "Produto A",
    ///   "precoUnitario": 12.5,
    ///   "quantidade": 2
    /// }
    ///
    /// Possíveis erros:
    /// - 404 NotFound: Pedido ou item não encontrado
    /// - 400 BadRequest: Argumentos inválidos ou operação inválida
    /// </remarks>
    [HttpPut("{id:guid}/itens/{itemId:guid}")]
    [SwaggerOperation(Summary = "Atualiza um item do pedido", Description = "Altera nome, preço e quantidade do item.")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> UpdateItem([FromRoute] Guid id, [FromRoute] Guid itemId, [FromBody] UpdateItemRequest request)
    {
        try
        {
            var order = await _service.UpdateItemAsync(id, itemId, request.Name, request.UnitPrice, request.Quantity);
            return Ok(Map(order));
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new ErrorResponse { Code = "NotFound", Message = "Pedido ou item não encontrado." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse { Code = "InvalidArgument", Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ErrorResponse { Code = "InvalidOperation", Message = ex.Message });
        }
    }

    /// <summary>
    /// Remover produtos do pedido.
    /// </summary>
    /// <remarks>
    /// Possíveis erros:
    /// - 404 NotFound: Pedido ou item não encontrado
    /// - 400 BadRequest: Operação inválida (ex.: pedido fechado)
    /// </remarks>
    [HttpDelete("{id:guid}/itens/{itemId:guid}")]
    [SwaggerOperation(Summary = "Remove um item do pedido", Description = "Remove o item pelo identificador.")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> RemoveItem([FromRoute] Guid id, [FromRoute] Guid itemId)
    {
        try
        {
            var order = await _service.RemoveItemAsync(id, itemId);
            return Ok(Map(order));
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new ErrorResponse { Code = "NotFound", Message = "Pedido ou item não encontrado." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ErrorResponse { Code = "InvalidOperation", Message = ex.Message });
        }
    }

    /// <summary>
    /// Fechar o pedido.
    /// </summary>
    /// <remarks>
    /// - 400 se o pedido não tiver itens.
    /// - 404 se o pedido não existir.
    /// </remarks>
    [HttpPost("{id:guid}/fechar")]
    [SwaggerOperation(Summary = "Fecha um pedido", Description = "Fecha o pedido se houver pelo menos um item.")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> Close([FromRoute] Guid id)
    {
        try
        {
            var order = await _service.CloseOrderAsync(id);
            return Ok(Map(order));
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new ErrorResponse { Code = "NotFound", Message = "Pedido não encontrado." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ErrorResponse { Code = "InvalidOperation", Message = ex.Message });
        }
    }
}