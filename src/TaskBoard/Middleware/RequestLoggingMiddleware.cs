using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace TaskBoard.Middleware;

/// <summary>
/// Middleware for logging HTTP request details including method, path, status code, and response time.
/// Logs are emitted at Information level for successful requests and Warning level for errors.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="RequestLoggingMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware delegate.</param>
    /// <param name="logger">The logger instance.</param>
    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Invokes the middleware to log HTTP request details.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async System.Threading.Tasks.Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var originalBodyStream = context.Response.Body;

        // Capture the original request path and method for logging
        var requestPath = context.Request.Path;
        var requestMethod = context.Request.Method;
        var requestQuery = context.Request.QueryString.HasValue ? context.Request.QueryString.Value : "";

        try
        {
            // Use a memory stream to capture the response body for logging
            using (var memoryStream = new MemoryStream())
            {
                context.Response.Body = memoryStream;

                await _next(context);

                stopwatch.Stop();
                var elapsedMs = stopwatch.ElapsedMilliseconds;

                var statusCode = context.Response.StatusCode;
                var logLevel = statusCode >= 400 ? LogLevel.Warning : LogLevel.Information;

                _logger.Log(
                    logLevel,
                    "HTTP {RequestMethod} {RequestPath}{QueryString} responded with {StatusCode} in {ElapsedMs}ms",
                    requestMethod,
                    requestPath,
                    requestQuery,
                    statusCode,
                    elapsedMs
                );

                // Reset the response stream position and copy to the original stream
                memoryStream.Position = 0;
                await memoryStream.CopyToAsync(originalBodyStream);
            }
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(
                ex,
                "Unhandled exception in HTTP {RequestMethod} {RequestPath}{QueryString} after {ElapsedMs}ms",
                requestMethod,
                requestPath,
                requestQuery,
                stopwatch.ElapsedMilliseconds
            );
            throw;
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }
}
