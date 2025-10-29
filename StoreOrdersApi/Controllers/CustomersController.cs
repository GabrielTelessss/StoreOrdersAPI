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
[Route("clientes")]
[Produces("application/json")]
[ApiExplorerSettings(GroupName = "Customers")]
[ApiVersion("1.0")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _db;
    public CustomersController(AppDbContext db) { _db = db; }

    /// <summary>
    /// Cadastra um novo cliente.
    /// </summary>
    /// <remarks>
    /// Exemplo de requisição:
    /// {
    ///   "nome": "João Silva",
    ///   "numero": "11 99999-0000",
    ///   "cpf": "123.456.789-00",
    ///   "endereco": "Rua A, 123"
    /// }
    /// </remarks>
    [HttpPost]
    [SwaggerOperation(Summary = "Cadastra cliente", Description = "Cria cliente com nome e dados opcionais.")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new ErrorResponse { Code = "InvalidArgument", Message = "Nome do cliente é obrigatório." });

        var entity = new Customer
        {
            Name = request.Name.Trim(),
            Number = string.IsNullOrWhiteSpace(request.Number) ? null : request.Number.Trim(),
            Cpf = string.IsNullOrWhiteSpace(request.Cpf) ? null : request.Cpf.Trim(),
            Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim()
        };
        _db.Customers.Add(entity);
        await _db.SaveChangesAsync();

        var dto = new CustomerDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Number = entity.Number,
            Cpf = entity.Cpf,
            Address = entity.Address
        };

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    /// <summary>
    /// Consulta cliente por ID.
    /// </summary>
    /// <remarks>
    /// Possíveis erros:
    /// - 404 NotFound: Cliente não encontrado
    /// 
    /// Exemplo de resposta (200):
    /// {
    ///   "id": "guid",
    ///   "name": "João Silva",
    ///   "number": "11 99999-0000",
    ///   "cpf": "123.456.789-00",
    ///   "address": "Rua A, 123"
    /// }
    /// </remarks>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(Summary = "Consultar cliente", Description = "Retorna dados do cliente pelo ID.")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(StoreOrdersApi.Infrastructure.SwaggerExamples.CustomerDtoExample))]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerDto>> GetById([FromRoute] Guid id)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c is null)
            return NotFound(new ErrorResponse { Code = "NotFound", Message = "Cliente não encontrado." });
        return Ok(new CustomerDto { Id = c.Id, Name = c.Name, Number = c.Number, Cpf = c.Cpf, Address = c.Address });
    }

    /// <summary>
    /// Lista todos os clientes.
    /// </summary>
    /// <remarks>
    /// Exemplo de resposta (200):
    /// [
    ///   { "id": "guid", "name": "João" },
    ///   { "id": "guid", "name": "Maria" }
    /// ]
    /// </remarks>
    [HttpGet]
    [SwaggerOperation(Summary = "Listar clientes", Description = "Retorna todos os clientes cadastrados.")]
    [ProducesResponseType(typeof(IEnumerable<CustomerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll()
    {
        var clientes = await _db.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Number = c.Number,
                Cpf = c.Cpf,
                Address = c.Address
            })
            .ToListAsync();
        return Ok(clientes);
    }

    [HttpPut("{id:guid}")]
    [SwaggerRequestExample(typeof(UpdateCustomerRequest), typeof(StoreOrdersApi.Infrastructure.SwaggerExamples.UpdateCustomerRequestExample))]
    [SwaggerOperation(
        Summary = "Atualiza um cliente pelo ID",
        Description = "Atualiza os dados do cliente identificado por ID. O CPF deve permanecer único.",
        Tags = new[] { "Customers" }
    )]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateById(Guid id, [FromBody] UpdateCustomerRequest request)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer == null)
        {
            return NotFound(new ErrorResponse
            {
                Code = "NotFound",
                Message = "Cliente não encontrado"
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
    
        var cpfInUse = await _db.Customers.AnyAsync(c => c.Cpf == request.Cpf && c.Id != id);
        if (cpfInUse)
        {
            return BadRequest(new ErrorResponse
            {
                Code = "Duplicate",
                Message = "CPF já cadastrado para outro cliente"
            });
        }
    
        customer.Name = request.Name;
        customer.Number = request.Number;
        customer.Cpf = request.Cpf;
        customer.Address = request.Address;
    
        await _db.SaveChangesAsync();
    
        var dto = new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Number = customer.Number,
            Cpf = customer.Cpf,
            Address = customer.Address
        };
    
        return Ok(dto);
    }
    
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Manager")]
    [SwaggerOperation(
        Summary = "Exclui um cliente pelo ID",
        Description = "Exclui o cliente se não estiver vinculado a pedidos com status 'Fechado'.",
        Tags = new[] { "Customers" }
    )]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteById(Guid id)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer == null)
        {
            return NotFound(new ErrorResponse
            {
                Code = "NotFound",
                Message = "Cliente não encontrado"
            });
        }
    
        var hasClosedOrders = await _db.Orders.AnyAsync(o => o.CustomerId == id && o.Status == Domain.OrderStatus.Closed);
        if (hasClosedOrders)
        {
            return BadRequest(new ErrorResponse
            {
                Code = "InvalidOperation",
                Message = "Não é possível excluir cliente vinculado a pedidos fechados"
            });
        }
    
        _db.Customers.Remove(customer);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}