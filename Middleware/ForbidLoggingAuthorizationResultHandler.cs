using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace Middleware;

public sealed class ForbidLoggingAuthorizationResultHandler(
    ILogger<ForbidLoggingAuthorizationResultHandler> logger) : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

    public Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Forbidden)
        {
            var correlationId = context.Items[CorrelationRequestMiddleware.CorrelationItemKey]?.ToString()
                ?? "desconocido";
            context.Items[CorrelationRequestMiddleware.ForbiddenWarningLoggedItemKey] = true;
            logger.LogWarning(
                "Forbidden request for resource {Method} {Path}; correlation ID {CorrelationId}",
                context.Request.Method,
                context.Request.Path.Value,
                correlationId);
        }

        return _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
    }
}
