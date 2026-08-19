using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VaultGuard.Api.Data;

namespace VaultGuard.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("audit-log")]
    public async Task<IActionResult> GetAuditLog([FromQuery] int take = 50) =>
        Ok(await _db.AuditLogs.OrderByDescending(a => a.TimestampUtc).Take(take).ToListAsync());

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers() =>
        Ok(await _db.Users.Select(u => new { u.Id, u.Email, u.DisplayName, u.MfaEnabled, u.LastLoginUtc }).ToListAsync());
}
