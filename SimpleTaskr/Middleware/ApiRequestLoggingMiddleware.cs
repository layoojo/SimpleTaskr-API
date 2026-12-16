using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;

namespace SimpleTaskr.Middleware;

public sealed class ApiRequestLoggingMiddleware(RequestDelegate next, ILogger<ApiRequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var path = context.Request.Path.Value ?? "/";
        var userId = context.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            }

            logger.LogError(
                "Unhandled API exception. Method: {Method}; Path: {Path}; StatusCode: {StatusCode}; UserId: {UserId}; TraceId: {TraceId}; ExceptionType: {ExceptionType}",
                context.Request.Method,
                path,
                context.Response.StatusCode,
                userId,
                context.TraceIdentifier,
                exception.GetType().Name);
            throw;
        }
        finally
        {
            stopwatch.Stop();
            logger.LogInformation(
                "API request completed. Method: {Method}; Path: {Path}; StatusCode: {StatusCode}; DurationMs: {DurationMs}; UserId: {UserId}; TraceId: {TraceId}",
                context.Request.Method,
                path,
                context.Response.StatusCode,
                stopwatch.Elapsed.TotalMilliseconds,
                userId,
                context.TraceIdentifier);
        }
    }
}
