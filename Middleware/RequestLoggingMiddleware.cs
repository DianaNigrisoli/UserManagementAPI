namespace UserManagementAPI.Middleware;

public sealed class RequestLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        finally
        {
            logger.LogInformation(
                "HTTP {Method} {Path} responded with status code {StatusCode}",
                context.Request.Method,
                $"{context.Request.Path}{context.Request.QueryString}",
                context.Response.StatusCode);
        }
    }
}