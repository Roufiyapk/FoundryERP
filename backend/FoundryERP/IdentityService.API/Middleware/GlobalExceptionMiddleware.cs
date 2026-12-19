
using System.Net;
using System.Text.Json;

namespace IdentityService.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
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
            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Clear();

            var statusCode = ex switch
            {
                UnauthorizedAccessException =>
                    (int)HttpStatusCode.Unauthorized,

                ArgumentException =>
                    (int)HttpStatusCode.BadRequest,

                KeyNotFoundException =>
                    (int)HttpStatusCode.NotFound,

                _ => (int)HttpStatusCode.InternalServerError
            };

            if (statusCode >= 500)
            {
                _logger.LogError(
                    ex,
                    "Unexpected server error. TraceId: {TraceId}",
                    context.TraceIdentifier);
            }
            else
            {
                _logger.LogWarning(
                    "Request failed with status {StatusCode}. Exception: {ExceptionType}. TraceId: {TraceId}",
                    statusCode,
                    ex.GetType().Name,
                    context.TraceIdentifier);
            }

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var response = new
            {
                statusCode,
                message = statusCode switch
                {
                    400 => "Invalid request.",
                    401 => "Unauthorized access.",
                    404 => "Resource not found.",
                    _ => "An unexpected error occurred. Please try again later."
                },
                traceId = context.TraceIdentifier
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}
