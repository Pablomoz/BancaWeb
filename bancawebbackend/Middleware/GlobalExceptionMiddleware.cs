using System.Net;
using System.Text.Json;
using BancaWeb.Api.DTOs;
using Microsoft.Data.SqlClient;

namespace BancaWeb.Api.Middleware;

/// <summary>
/// Middleware global para capturar excepciones y devolver respuestas HTTP estandarizadas (ApiResponse).
/// </summary>
public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            logger.LogWarning(ex, "Error de validación de negocio en SQL Server: {Message}", ex.Message);
            await WriteErrorAsync(context, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (SqlException ex)
        {
            logger.LogError(ex, "Error de base de datos SQL Server.");
            await WriteErrorAsync(context, HttpStatusCode.ServiceUnavailable, "Error de comunicación con SQL Server.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Excepción no controlada en BancaWeb API.");
            await WriteErrorAsync(context, HttpStatusCode.InternalServerError, "Error interno del servidor al procesar la solicitud.");
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, HttpStatusCode statusCode, string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        var payload = ApiResponse<object>.Error(message);
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, JsonOptions));
    }
}
