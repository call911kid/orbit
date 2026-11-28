<div align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset=".github/assets/icon-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset=".github/assets/icon-light.svg" />
    <img src=".github/assets/icon-light.svg" alt="Orbit logo" width="72" height="72" />
  </picture>
  <h1>Orbit</h1>
</div>

Orbit is a self-hosted job monitoring platform designed to run on your own server. It continuously tracks openings across multiple hiring sources, filters postings based on your exact career preferences, and delivers real-time alerts the moment matching opportunities are published. It began as a learning project and evolved into a personal monitoring service.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Microsoft SQL Server (local instance, LocalDB, Docker, or hosted)

## Local Setup

### 1. Configure Settings

Copy `appsettings.example` to `src/Orbit/Orbit.PL/appsettings.json`:

```powershell
Copy-Item appsettings.example src/Orbit/Orbit.PL/appsettings.json
```

Update `DefaultConnection` in `appsettings.json`:
- LocalDB: `Server=(localdb)\\mssqllocaldb;Database=OrbitDb;Trusted_Connection=True;MultipleActiveResultSets=true;`
- Local instance: `Server=localhost;Database=OrbitDb;Trusted_Connection=True;TrustServerCertificate=True;`

Set `Authentication:ApiKey` to your preferred key.

> Note: Database migrations apply automatically on application startup.

### 2. Run Application

```powershell
dotnet run --project src/Orbit/Orbit.PL/Orbit.PL.csproj
```

Available endpoints:
- Swagger: `https://localhost:7220/swagger`
- Hangfire Dashboard: `https://localhost:7220/hangfire`
- Management Console: `https://localhost:7220/console`
- Health Check: `https://localhost:7220/api/health`

## Guides

- [Telegram Setup](docs/guides/telegram-setup.md) - Get a Telegram bot token and chat ID.

## Deployment

Detailed deployment guides are available in `docs/deployment/`:

- [GitHub Actions (MonsterASP)](docs/deployment/github-actions-monsterasp.md) - Automated CI/CD deployment and required GitHub secrets.
- [Manual Deployment](docs/deployment/manual-deployment.md) - Publish and run directly on a local or remote server.
