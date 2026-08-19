using VaultGuard.Api.Data;
using VaultGuard.Api.Models;

namespace VaultGuard.Api.Middleware;

/// <summary>
/// Writes an audit trail entry for every request touching a sensitive route
/// (auth + admin endpoints). Real deployments would ship these to a SIEM
/// (Splunk / Sentinel / ELK) instead of the local database.
/// </summary>
public class AuditLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditLoggingMiddleware> _logger;

    public AuditLoggingMiddleware(RequestDelegate next, ILogger<AuditLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, AppDbContext db)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        var isSensitive = path.StartsWith("/api/auth") || path.StartsWith("/api/admin");

        await _next(context);

        if (isSensitive)
        {
            var entry = new AuditLogEntry
            {
                UserId = context.User.Identity?.Name,
                Action = $"{context.Request.Method} {path}",
                Resource = path,
                Success = context.Response.StatusCode < 400,
                IpAddress = context.Connection.RemoteIpAddress?.ToString()
            };
            db.AuditLogs.Add(entry);
            await db.SaveChangesAsync();
            _logger.LogInformation("Audit: {Action} -> {Status}", entry.Action, context.Response.StatusCode);
        }
    }
}
