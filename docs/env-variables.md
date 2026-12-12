# Environment Variables (Backend)

`.env` uses flat names (see `.env.example`). ASP.NET Core reads nested config keys,
where `__` in an env variable name means `:` (e.g. `Jwt__Secret` = `Jwt:Secret`).
The mapping is done in `docker-compose.yml` under the `backend` service.

## Mapping

| `.env` | Backend env (compose `environment:`) | Required | Read by |
|---|---|---|---|
| `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD` | `ConnectionStrings__DefaultConnection` (built from the three) | yes | `GetConnectionString("DefaultConnection")` |
| `JWT_SECRET` | `Jwt__Secret` | yes, min 32 chars | `JwtOptions.Secret` |
| `JWT_EXPIRES_MINUTES` | `Jwt__ExpiresMinutes` | no (default 60, 1–1440) | `JwtOptions.ExpiresMinutes` |
| `SMTP_HOST` | `Smtp__Host` | yes | `SmtpOptions.Host` |
| `SMTP_PORT` | `Smtp__Port` | no (default 1025) | `SmtpOptions.Port` |
| `SMTP_FROM` | `Smtp__From` | yes, valid email | `SmtpOptions.From` |
| `SEED_ADMIN_EMAIL` | `Seed__AdminEmail` | no | `SeedOptions.AdminEmail` |
| `SEED_ADMIN_PASSWORD` | `Seed__AdminPassword` | no | `SeedOptions.AdminPassword` |

The backend validates these at startup (`ValidateOnStart`): a missing or invalid
value stops the container with an `OptionsValidationException` instead of failing later.

## docker-compose.yml snippet

```yaml
  backend:
    build: ./backend
    environment:
      ASPNETCORE_ENVIRONMENT: Production
      ConnectionStrings__DefaultConnection: "Host=postgres;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}"
      Jwt__Secret: ${JWT_SECRET}
      Jwt__ExpiresMinutes: ${JWT_EXPIRES_MINUTES}
      Smtp__Host: ${SMTP_HOST}
      Smtp__Port: ${SMTP_PORT}
      Smtp__From: ${SMTP_FROM}
      Seed__AdminEmail: ${SEED_ADMIN_EMAIL}
      Seed__AdminPassword: ${SEED_ADMIN_PASSWORD}
    depends_on:
      postgres:
        condition: service_healthy   # backend applies migrations on startup; DB must be ready

  postgres:
    # ...
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U $${POSTGRES_USER} -d $${POSTGRES_DB}"]
      interval: 5s
      timeout: 5s
      retries: 10
```

## Local development (`dotnet run`, without Docker)

The root `.env` is not loaded by `dotnet run`. Use user-secrets (same keys, `:` separator),
from `backend/TeamFlow.Api`:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=teamflow;Username=teamflow;Password=<POSTGRES_PASSWORD>"
dotnet user-secrets set "Jwt:Secret" "$(openssl rand -base64 48)"
```

SMTP defaults for local dev (`localhost:1025`) are in `appsettings.Development.json`.
Env variables override everything, e.g. `Jwt__Secret=... dotnet run`.
