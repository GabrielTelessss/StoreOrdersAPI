using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreOrdersApi.Contracts;
using StoreOrdersApi.Domain;
using StoreOrdersApi.Infrastructure.Data;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;
using Swashbuckle.AspNetCore.Filters;

namespace StoreOrdersApi.Controllers;

[ApiController]
[Route("vendedores")]
[Produces("application/json")]
[ApiExplorerSettings(GroupName = "Sellers")]
[ApiVersion("1.0")]
[Authorize]
public class SellersController : ControllerBase
{
    private readonly AppDbContext _db;
    public SellersController(AppDbContext db) { _db = db; }

    /// <summary>
    /// Cadastra um novo vendedor.
    /// </summary>
    /// <remarks>
    /// Exemplo de requisição:
    /// {
    ///   "nome": "Maria Souza",
    ///   "dataNascimento": "1990-05-10",
    ///   "cpf": "987.654.321-00"
    /// }
    /// </remarks>
    [HttpPost]
    [SwaggerOperation(Summary = "Cadastra vendedor", Description = "Cria vendedor com nome, data de nascimento e CPF.")]
    [ProducesResponseType(typeof(SellerDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SellerDto>> Create([FromBody] CreateSellerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new ErrorResponse { Code = "InvalidArgument", Message = "Nome do vendedor é obrigatório." });
        if (string.IsNullOrWhiteSpace(request.Cpf))
            return BadRequest(new ErrorResponse { Code = "InvalidArgument", Message = "CPF é obrigatório." });

        var existsCpf = await _db.Sellers.AnyAsync(s => s.Cpf.ToLower() == request.Cpf.Trim().ToLower());
        if (existsCpf)
            return BadRequest(new ErrorResponse { Code = "Duplicate", Message = "CPF já cadastrado para outro vendedor." });

        var entity = new Seller
        {
            Name = request.Name.Trim(),
            BirthDate = request.BirthDate,
            Cpf = request.Cpf.Trim()
        };
        _db.Sellers.Add(entity);
        await _db.SaveChangesAsync();

        var dto = new SellerDto
        {
            Id = entity.Id,
            Name = entity.Name,
            BirthDate = entity.BirthDate,
            Cpf = entity.Cpf
        };

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    /// <summary>
    /// Consulta vendedor por ID.
    /// </summary>
    /// <remarks>
    /// Possíveis erros:
    /// - 404 NotFound: Vendedor não encontrado
    /// 
    /// Exemplo de resposta (200):
    /// {
    ///   "id": "guid",
    ///   "name": "Maria Souza",
    ///   "birthDate": "1990-05-10",
    ///   "cpf": "987.654.321-00"
    /// }
    /// </remarks>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(Summary = "Consultar vendedor", Description = "Retorna dados do vendedor pelo ID.")]
    [ProducesResponseType(typeof(SellerDto), StatusCodes.Status200OK)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(StoreOrdersApi.Infrastructure.SwaggerExamples.SellerDtoExample))]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SellerDto>> GetById([FromRoute] Guid id)
    {
        var s = await _db.Sellers.FindAsync(id);
        if (s is null)
            return NotFound(new ErrorResponse { Code = "NotFound", Message = "Vendedor não encontrado." });
        return Ok(new SellerDto { Id = s.Id, Name = s.Name, BirthDate = s.BirthDate, Cpf = s.Cpf });
    }

    /// <summary>
    /// Lista todos os vendedores.
    /// </summary>
    /// <remarks>
    /// Exemplo de resposta (200):
    /// [
    ///   { "id": "guid", "name": "Carlos" },
    ///   { "id": "guid", "name": "Ana" }
    /// ]
    /// </remarks>
    [HttpGet]
    [SwaggerOperation(Summary = "Listar vendedores", Description = "Retorna todos os vendedores cadastrados.")]
    [ProducesResponseType(typeof(IEnumerable<SellerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<SellerDto>>> GetAll()
    {
        var vendedores = await _db.Sellers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new SellerDto
            {
                Id = s.Id,
                Name = s.Name,
                BirthDate = s.BirthDate,
                Cpf = s.Cpf
            })
            .ToListAsync();
        return Ok(vendedores);
    }

    [HttpPut("{id:guid}")]
    [SwaggerRequestExample(typeof(UpdateSellerRequest), typeof(StoreOrdersApi.Infrastructure.SwaggerExamples.UpdateSellerRequestExample))]
    [SwaggerOperation(
        Summary = "Atualiza um vendedor pelo ID",
        Description = "Atualiza os dados do vendedor identificado por ID. O CPF deve permanecer único.",
        Tags = new[] { "Sellers" }
    )]
    [ProducesResponseType(typeof(SellerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateById(Guid id, [FromBody] UpdateSellerRequest request)
    {
        var seller = await _db.Sellers.FindAsync(id);
        if (seller == null)
        {
            return NotFound(new ErrorResponse
            {
                Code = "NotFound",
                Message = "Vendedor não encontrado"
            });
        }
    
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Cpf))
        {
            return BadRequest(new ErrorResponse
            {
                Code = "InvalidArgument",
                Message = "Nome e CPF são obrigatórios"
            });
        }
    
        var cpfInUse = await _db.Sellers.AnyAsync(s => s.Cpf == request.Cpf && s.Id != id);
        if (cpfInUse)
        {
            return BadRequest(new ErrorResponse
            {
                Code = "Duplicate",
                Message = "CPF já cadastrado para outro vendedor"
            });
        }
    
        seller.Name = request.Name;
        seller.BirthDate = request.BirthDate;
        seller.Cpf = request.Cpf;
    
        await _db.SaveChangesAsync();
    
        var dto = new SellerDto
        {
            Id = seller.Id,
            Name = seller.Name,
            BirthDate = seller.BirthDate,
            Cpf = seller.Cpf
        };
    
        return Ok(dto);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Manager")]
    [SwaggerOperation(
        Summary = "Exclui um vendedor pelo ID",
        Description = "Exclui o vendedor se não estiver vinculado a pedidos com status 'Fechado'.",
        Tags = new[] { "Sellers" }
    )]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteById(Guid id)
    {
        var seller = await _db.Sellers.FindAsync(id);
        if (seller == null)
        {
            return NotFound(new ErrorResponse
            {
                Code = "NotFound",
                Message = "Vendedor não encontrado"
            });
        }
    
        var hasClosedOrders = await _db.Orders.AnyAsync(o => o.SellerId == id && o.Status == Domain.OrderStatus.Closed);
        if (hasClosedOrders)
        {
            return BadRequest(new ErrorResponse
            {
                Code = "InvalidOperation",
                Message = "Não é possível excluir vendedor vinculado a pedidos fechados"
            });
        }
    
        _db.Sellers.Remove(seller);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}