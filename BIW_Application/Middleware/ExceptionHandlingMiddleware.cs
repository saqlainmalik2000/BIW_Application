using System.Text.Json;

namespace BIW_Application.Middleware;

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
            _logger.LogError(ex, "Unhandled exception");
            context.Response.StatusCode = 500;
            if (context.Request.Path.StartsWithSegments("/api") || context.Request.Headers.Accept.Any(a => a.Contains("application/json")))
            {
                context.Response.ContentType = "application/json";
                var obj = new { error = "An error occurred." };
                await context.Response.WriteAsync(JsonSerializer.Serialize(obj));
            }
            else
            {
                context.Response.Redirect("/Home/Error");
            }
        }
    }
}
