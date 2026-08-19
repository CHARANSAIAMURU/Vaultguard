# VaultGuard — Secure Identity & Access Management Platform

An ASP.NET Core Identity + JWT authentication/authorization API with role-based access
control and a built-in audit trail — the kind of IAM backbone real platforms put in
front of every other service.

## What it demonstrates
- **ASP.NET Core Identity** for user management (hashing, lockout policy, password rules).
- **JWT access tokens + opaque refresh tokens**, claims-based (`sub`, `email`, `role[]`, `mfa`).
- **Role-based authorization** (`[Authorize(Roles = "Admin")]`) protecting admin routes.
- **Audit logging middleware** — every `/api/auth` and `/api/admin` call is written to an
  audit log (who, what, when, from where, success/fail) — mirrors what you'd ship to a SIEM.
- Account lockout after repeated failed logins (brute-force mitigation).

## Tech stack
ASP.NET Core 8 Identity · JWT Bearer Authentication · EF Core (InMemory, swappable to SQL Server) ·
Serilog · Swashbuckle (Swagger)

## Project structure
```
VaultGuard.Api/
├── Controllers/
│   ├── AuthController.cs        # POST /api/auth/register, /api/auth/login
│   └── AdminController.cs       # GET /api/admin/audit-log, /api/admin/users (Admin only)
├── Services/
│   ├── ITokenService.cs
│   └── TokenService.cs          # JWT issuance
├── Middleware/
│   └── AuditLoggingMiddleware.cs
├── Models/
│   └── ApplicationUser.cs       # + AuditLogEntry
├── Data/
│   └── AppDbContext.cs
├── Program.cs
├── appsettings.json
└── VaultGuard.Api.csproj
```

## Running it
```bash
cd VaultGuard.Api
dotnet restore
dotnet run
```
Open `https://localhost:5001/swagger`.

## Try it
```bash
# Register
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"S3cure!Passw0rd","displayName":"Admin User"}'

# Log in — returns a JWT access token
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"S3cure!Passw0rd"}'

# Use the token against a protected admin route
curl https://localhost:5001/api/admin/audit-log \
  -H "Authorization: Bearer <accessToken>"
```

## Security notes / where this goes next
- Swap `Jwt:SigningKey` for a reference pulled from **Azure Key Vault** at startup.
- Add MFA (TOTP) enforcement — the `MfaEnabled` flag is already modeled.
- Point audit log writes at **Splunk/Sentinel/ELK** instead of the local table.
- Add rate-limiting middleware (`AspNetCoreRateLimit`) in front of `/api/auth/login`.
