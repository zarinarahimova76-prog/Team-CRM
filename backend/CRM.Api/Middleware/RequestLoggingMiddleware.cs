namespace CRM.Api.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var userName = context.User.Identity?.Name ?? "Anonymous";

        _logger.LogInformation(
            "User {UserName} sent {Method} request to {Path}",
            userName,
            context.Request.Method,
            context.Request.Path);

        try
        {
            await _next(context);
        }
        finally
        {
            _logger.LogInformation(
                "Response for {UserName}: {StatusCode}",
                userName,
                context.Response.StatusCode);
        }
    }
}
