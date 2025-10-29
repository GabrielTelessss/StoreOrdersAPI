using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StoreOrdersApi.Contracts;

namespace StoreOrdersApi.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException vex)
        {
            var details = string.Join("; ", vex.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}"));
            await WriteErrorAsync(context, HttpStatusCode.BadRequest, new ErrorResponse
            {
                Code = "ValidationError",
                Message = "Falha de validação",
                Details = details
            });
        }
        catch (UnauthorizedAccessException uaex)
        {
            await WriteErrorAsync(context, HttpStatusCode.Unauthorized, new ErrorResponse
            {
                Code = "Unauthorized",
                Message = "Acesso não autorizado",
                Details = _env.IsDevelopment() ? uaex.Message : null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await WriteErrorAsync(context, HttpStatusCode.InternalServerError, new ErrorResponse
            {
                Code = "ServerError",
                Message = "Ocorreu um erro interno.",
                Details = _env.IsDevelopment() ? ex.Message : null
            });
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, HttpStatusCode statusCode, ErrorResponse payload)
    {
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}