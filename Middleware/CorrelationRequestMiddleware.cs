using System.Diagnostics;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using Serilog.Context;

namespace Middleware;

public sealed class CorrelationRequestMiddleware(
    RequestDelegate next,
    ILogger<CorrelationRequestMiddleware> logger)
{
    private const string CorrelationHeader = "X-Correlation-Id";
    public const string CorrelationItemKey = "CorrelationId";
    public const string ForbiddenWarningLoggedItemKey = "ForbiddenWarningLogged";

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = Guid.NewGuid().ToString("N");
        context.Items[CorrelationItemKey] = correlationId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[CorrelationHeader] = correlationId;
            return Task.CompletedTask;
        });

        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "desconocido";
        var userAgent = context.Request.Headers.UserAgent.ToString();
        var fingerprint = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes($"{ip}|{userAgent}")))[..16].ToLowerInvariant();

        using (LogContext.PushProperty("CorrelationId", correlationId))
        using (LogContext.PushProperty("ClientFingerprint", fingerprint))
        {
            var stopwatch = Stopwatch.StartNew();
            try
            {
                await next(context);
            }
            finally
            {
                stopwatch.Stop();
                var userId = context.User.Identity?.IsAuthenticated == true
                    ? context.User.FindFirstValue("sub") ??
                      context.User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                      context.User.Identity.Name ??
                      "autenticado"
                    : "anonimo";

                if (context.Response.StatusCode == StatusCodes.Status403Forbidden &&
                    context.Items[ForbiddenWarningLoggedItemKey] is not true)
                {
                    logger.LogWarning(
                        "Forbidden response for resource {Method} {Path}; correlation ID {CorrelationId}",
                        context.Request.Method,
                        context.Request.Path.Value,
                        correlationId);
                }

                logger.LogInformation(
                    "{Method} {Path} responded {StatusCode} in {DurationMs} ms for user {UserId}",
                    context.Request.Method,
                    context.Request.Path.Value,
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds,
                    userId);
            }
        }
    }
}
