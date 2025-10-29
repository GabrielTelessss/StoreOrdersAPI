using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreOrdersApi.Contracts;
using StoreOrdersApi.Domain;
using StoreOrdersApi.Infrastructure.Data;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;

namespace StoreOrdersApi.Controllers;

[ApiController]
[Route("itens")]
[Produces("application/json")]
[ApiExplorerSettings(GroupName = "Items")]
[ApiVersion("1.0")]
[Authorize]
public class ItemsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ItemsController(AppDbContext db) { _db = db; }

    /// <summary>
    /// Cadastra um novo item de catálogo.
    /// </summary>
    /// <remarks>
    /// Exemplo de requisição:
    /// {
    ///   "nome": "Camiseta Preta",
    ///   "precoUnitario": 59.90
    /// }
    /// </remarks>
    [HttpPost]
    [SwaggerOperation(Summary = "Cadastra item", Description = "Cria item de catálogo com SKU, nome, descrição e preço.", Tags = new[] { "Items" })]
    [ProducesResponseType(typeof(ItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ItemDto>> Create([FromBody] CreateCatalogItemRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new ErrorResponse { Code = "InvalidArgument", Message = "Nome do item é obrigatório." });

        if (string.IsNullOrWhiteSpace(request.Sku))
            return BadRequest(new ErrorResponse { Code = "InvalidArgument", Message = "SKU do item é obrigatório." });

        // Verificar se SKU já existe
        var existingSku = await _db.Items.AnyAsync(i => i.Sku == request.Sku.Trim());
        if (existingSku)
        {
            return BadRequest(new ErrorResponse 
            { 
                Code = "DuplicateSku", 
                Message = "Já existe um item com este SKU." 
            });
        }

        var entity = new Item
        {
            Sku = request.Sku.Trim(),
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            UnitPrice = request.UnitPrice,
            IsActive = request.IsActive
        };
        _db.Items.Add(entity);
        await _db.SaveChangesAsync();

        var dto = new ItemDto
        {
            Id = entity.Id,
            Sku = entity.Sku,
            Nome = entity.Name,
            Descricao = entity.Description,
            PrecoUnitario = entity.UnitPrice,
            Ativo = entity.IsActive,
            CriadoEm = entity.CriadoEm,
            AtualizadoEm = entity.AtualizadoEm
        };

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    /// <summary>
    /// Consulta item de catálogo por ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(Summary = "Consultar item", Description = "Retorna dados do item pelo ID.", Tags = new[] { "Items" })]
    [ProducesResponseType(typeof(ItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ItemDto>> GetById([FromRoute] Guid id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item is null)
            return NotFound(new ErrorResponse { Code = "NotFound", Message = "Item não encontrado." });
        
        var dto = new ItemDto 
        { 
            Id = item.Id, 
            Sku = item.Sku,
            Nome = item.Name, 
            Descricao = item.Description,
            PrecoUnitario = item.UnitPrice,
            Ativo = item.IsActive,
            CriadoEm = item.CriadoEm,
            AtualizadoEm = item.AtualizadoEm
        };
        
        return Ok(dto);
    }

    /// <summary>
    /// Lista todos os itens de catálogo.
    /// </summary>
    [HttpGet]
    [SwaggerOperation(Summary = "Listar itens", Description = "Retorna todos os itens cadastrados.", Tags = new[] { "Items" })]
    [ProducesResponseType(typeof(IEnumerable<ItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ItemDto>>> GetAll()
    {
        var itens = await _db.Items
            .AsNoTracking()
            .OrderBy(i => i.Name)
            .Select(i => new ItemDto
            {
                Id = i.Id,
                Sku = i.Sku,
                Nome = i.Name,
                Descricao = i.Description,
                PrecoUnitario = i.UnitPrice,
                Ativo = i.IsActive,
                CriadoEm = i.CriadoEm,
                AtualizadoEm = i.AtualizadoEm
            })
            .ToListAsync();
        return Ok(itens);
    }

    /// <summary>
    /// Atualiza um item de catálogo pelo ID.
    /// </summary>
    [HttpPut("{id:guid}")]
    [SwaggerOperation(Summary = "Atualiza item", Description = "Atualiza SKU, nome, descrição, preço e status do item.", Tags = new[] { "Items" })]
    [ProducesResponseType(typeof(ItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateById(Guid id, [FromBody] UpdateCatalogItemRequest request)
    {
        var item = await _db.Items.FindAsync(id);
        if (item == null)
        {
            return NotFound(new ErrorResponse
            {
                Code = "NotFound",
                Message = "Item não encontrado"
            });
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new ErrorResponse
            {
                Code = "InvalidArgument",
                Message = "Nome é obrigatório"
            });
        }

        if (string.IsNullOrWhiteSpace(request.Sku))
        {
            return BadRequest(new ErrorResponse
            {
                Code = "InvalidArgument",
                Message = "SKU é obrigatório"
            });
        }

        // Verificar se SKU já existe em outro item
        var existingSku = await _db.Items.AnyAsync(i => i.Sku == request.Sku.Trim() && i.Id != id);
        if (existingSku)
        {
            return BadRequest(new ErrorResponse 
            { 
                Code = "DuplicateSku", 
                Message = "Já existe outro item com este SKU." 
            });
        }

        item.Sku = request.Sku.Trim();
        item.Name = request.Name.Trim();
        item.Description = request.Description?.Trim();
        item.UnitPrice = request.UnitPrice;
        item.IsActive = request.IsActive;
        
        await _db.SaveChangesAsync();

        var dto = new ItemDto
        {
            Id = item.Id,
            Sku = item.Sku,
            Nome = item.Name,
            Descricao = item.Description,
            PrecoUnitario = item.UnitPrice,
            Ativo = item.IsActive,
            CriadoEm = item.CriadoEm,
            AtualizadoEm = item.AtualizadoEm
        };

        return Ok(dto);
    }

    /// <summary>
    /// Exclui um item de catálogo pelo ID.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Manager")]
    [SwaggerOperation(Summary = "Exclui item", Description = "Remove item do catálogo. Não é possível excluir itens vinculados a pedidos fechados.", Tags = new[] { "Items" })]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteById(Guid id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item == null)
        {
            return NotFound(new ErrorResponse
            {
                Code = "NotFound",
                Message = "Item não encontrado"
            });
        }

        // Verificar se o item está vinculado a pedidos fechados
        // Como usamos snapshot (nome e preço copiados), verificamos pelo nome do item
        var hasClosedOrdersWithItem = await _db.OrderItems
            .AnyAsync(oi => oi.Name == item.Name && 
                           _db.Orders.Any(o => o.Id == oi.OrderId && o.Status == Domain.OrderStatus.Closed));

        if (hasClosedOrdersWithItem)
        {
            return BadRequest(new ErrorResponse
            {
                Code = "ItemLinkedToClosedOrders",
                Message = "Não é possível excluir este item pois ele está vinculado a pedidos fechados."
            });
        }

        _db.Items.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}