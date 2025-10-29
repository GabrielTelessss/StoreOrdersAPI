using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StoreOrdersApi.Contracts;
using StoreOrdersApi.Domain;
using StoreOrdersApi.Infrastructure.Data;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.Filters;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StoreOrdersApi.Controllers;

[ApiController]
[Route("auth")]
[Produces("application/json")]
[ApiExplorerSettings(GroupName = "Auth")]
[ApiVersion("1.0")] 
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    private string GenerateToken(Manager manager, TimeSpan lifetime)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? ""));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.Add(lifetime);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, manager.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, manager.Email),
            new Claim("name", manager.Name),
            new Claim(ClaimTypes.Role, "Manager")
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Registra um gerente e retorna JWT.
    /// </summary>
    /// <remarks>
    /// Exemplo de requisição:
    /// {
    ///   "name": "Admin",
    ///   "email": "admin@store.local",
    ///   "password": "admin123"
    /// }
    /// </remarks>
    [HttpPost("register-manager")]
    [AllowAnonymous]
    [SwaggerOperation(Summary = "Registra um gerente e retorna JWT", Tags = new[] { "Auth" })]
    [SwaggerRequestExample(typeof(RegisterManagerRequest), typeof(StoreOrdersApi.Infrastructure.SwaggerExamples.RegisterManagerRequestExample))]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(StoreOrdersApi.Infrastructure.SwaggerExamples.AuthResponseExample))]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthResponse>> RegisterManager([FromBody] RegisterManagerRequest request)
    {
        if (await _db.Managers.AnyAsync(m => m.Email == request.Email))
        {
            return BadRequest(new ErrorResponse { Code = "EmailInUse", Message = "Email já está em uso" });
        }

        var manager = new Manager
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        _db.Managers.Add(manager);
        await _db.SaveChangesAsync();

        var token = GenerateToken(manager, TimeSpan.FromHours(8));
        return Ok(new AuthResponse { Token = token, ExpiresAt = DateTime.UtcNow.AddHours(8) });
    }

    /// <summary>
    /// Realiza login de gerente e retorna JWT.
    /// </summary>
    /// <remarks>
    /// Exemplo de requisição:
    /// {
    ///   "email": "admin@store.local",
    ///   "password": "admin123"
    /// }
    /// </remarks>
    [HttpPost("login")]
    [AllowAnonymous]
    [SwaggerOperation(Summary = "Realiza login de gerente e retorna JWT", Tags = new[] { "Auth" })]
    [SwaggerRequestExample(typeof(LoginRequest), typeof(StoreOrdersApi.Infrastructure.SwaggerExamples.LoginRequestExample))]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(StoreOrdersApi.Infrastructure.SwaggerExamples.AuthResponseExample))]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var manager = await _db.Managers.FirstOrDefaultAsync(m => m.Email == request.Email);
        if (manager == null || !BCrypt.Net.BCrypt.Verify(request.Password, manager.PasswordHash))
        {
            return Unauthorized(new ErrorResponse { Code = "InvalidCredentials", Message = "Credenciais inválidas" });
        }

        var token = GenerateToken(manager, TimeSpan.FromHours(8));
        return Ok(new AuthResponse { Token = token, ExpiresAt = DateTime.UtcNow.AddHours(8) });
    }

    /// <summary>
    /// Retorna informações do usuário autenticado.
    /// </summary>
    /// <remarks>
    /// Enviar o cabeçalho de autorização:
    /// 
    /// Authorization: Bearer {token}
    /// 
    /// Exemplo de resposta (200):
    /// {
    ///   "nome": "Admin",
    ///   "email": "admin@store.local",
    ///   "role": "Manager"
    /// }
    /// </remarks>
    [HttpGet("me")]
    [Authorize]
    [SwaggerOperation(Summary = "Retorna informações do usuário autenticado", Tags = new[] { "Auth" })]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Me()
    {
        var name = User.FindFirst("name")?.Value;
        var email = User.FindFirst(JwtRegisteredClaimNames.Email)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        return Ok(new { nome = name, email, role });
    }
}