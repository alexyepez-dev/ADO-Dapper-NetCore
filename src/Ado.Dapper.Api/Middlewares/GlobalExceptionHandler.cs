using System.Text.Json;

namespace Ado.Dapper.Api.Middlewares;

public class GlobalExceptionHandler
(
    RequestDelegate next,
    ILogger<GlobalExceptionHandler> logger
)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<GlobalExceptionHandler> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError
            (
                "Error en {Method} {Path}: {Message}",
                context.Request.Method,
                context.Request.Path,
                ex.Message
            );

            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = 500;

        var response = new
        {
            statusCode = context.Response.StatusCode,
            message = "We're sorry, occurred error server.",
            detail = exception.Message
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
