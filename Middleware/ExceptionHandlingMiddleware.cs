using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace WarmatApi.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado en {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail) = exception switch
        {
            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                "Recurso no encontrado",
                exception.Message),

            ArgumentException or FormatException => (
                StatusCodes.Status400BadRequest,
                "Petición incorrecta",
                exception.Message),

            SqlException sqlEx when sqlEx.Number is 2627 or 2601 => (
                StatusCodes.Status409Conflict,
                "Dato duplicado",
                "Ya existe un registro con ese valor único."),

            SqlException sqlEx when sqlEx.Number == 547 => (
                StatusCodes.Status409Conflict,
                "Conflicto de integridad referencial",
                "No se puede completar la operación porque existen registros relacionados o la referencia no existe."),

            SqlException sqlEx when sqlEx.Number is -1 or 2 or 53 or 258 or 4060 => (
                StatusCodes.Status503ServiceUnavailable,
                "Base de datos no disponible",
                "No se pudo conectar con SQL Server. Comprueba que el servicio de base de datos esté activo."),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor",
                "Ha ocurrido un error inesperado al procesar la petición.")
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problem);
    }
}