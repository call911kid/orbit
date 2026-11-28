# Manual Deployment

Instructions for publishing and hosting the app directly on a local server, VM, or self-hosted host without automated CI/CD.

## Prerequisites

- .NET 10 ASP.NET Core Hosting Bundle (or SDK)
- Microsoft SQL Server instance reachable from the host

## Publish Application

Generate the published binaries in Release configuration:

```powershell
dotnet publish src/Orbit/Orbit.PL/Orbit.PL.csproj -c Release -o ./publish
```

## Configure Production Settings

Create `./publish/appsettings.json` (or copy `appsettings.example` into `./publish/`):

```powershell
Copy-Item appsettings.example ./publish/appsettings.json
```

Edit `./publish/appsettings.json` with production values:
- `ConnectionStrings:DefaultConnection`: Production SQL Server connection string
- `Authentication:ApiKey`: Master admin API key for endpoint authorization; it cannot be changed from within the system itself and can only be changed by updating this configuration value
- `Console:Enabled`: `true` to serve the web dashboard, `false` to disable it

## Run Service

Run directly using the .NET runtime:

```powershell
cd ./publish
dotnet Orbit.PL.dll
```

> Note: EF Core database migrations apply automatically on application startup.
