# DinoTrike MAUI Apps

.NET MAUI monorepo app factory: multiple apps sharing core infrastructure (Supabase, Sentry, DevFlow).

## Tech Stack

- **.NET 10** / MAUI (Android, iOS, Mac Catalyst, Windows)
- **CommunityToolkit.Mvvm** — MVVM with source generators
- **CommunityToolkit.Maui** — UI helpers and converters
- **Supabase** (supabase-csharp) — auth, database, storage
- **Sentry.Maui** — error tracking and performance
- **Microsoft.Maui.DevFlow.Agent** — in-app automation agent (debug only)
- **xUnit + Moq** — unit testing
- **Maestro** — E2E testing (per-app)

## Project Structure

```
src/
  apps/                    MAUI app projects (one per app)
    VoxNotes/              First app
  packages/                Shared class libraries
    DinoTrike.Core/        Shared services (Auth, Supabase, config)
  tests/                   Test projects
    DinoTrike.Core.Tests/  Shared service tests
    VoxNotes.Tests/        Per-app VM tests
```

## Commands

```bash
# Build everything
dotnet restore
dotnet build

# Build specific app for Android
dotnet build src/apps/VoxNotes/VoxNotes.csproj -f net10.0-android -c Debug

# Run on connected device
dotnet build src/apps/VoxNotes/VoxNotes.csproj -f net10.0-android -t:Run

# Build release APK
dotnet publish src/apps/VoxNotes/VoxNotes.csproj -f net10.0-android -c Release -p:AndroidPackageFormat=apk -o ./artifacts

# Run all tests
dotnet test

# Run specific test project
dotnet test src/tests/VoxNotes.Tests/VoxNotes.Tests.csproj

# Maestro E2E (per-app)
maestro test src/apps/VoxNotes/.maestro/smoke.yaml
```

## Architecture

- **Monorepo** — `apps/` + `packages/` + `tests/` with per-directory `Directory.Build.props`
- **DinoTrike.Core** targets `net10.0` (no MAUI dependency) — pure service interfaces and implementations
- **Each app** targets platform TFMs, references DinoTrike.Core via `<ProjectReference>`
- **DI registration** — shared services via `builder.Services.AddDinoTrikeCore(config)`, app-specific VMs/Pages registered per-app
- **ISessionPersistor** abstraction — each app provides MAUI `SecureStorage` implementation
- **IDinoTrikeConfig** interface — each app provides its own config (Supabase URL, Sentry DSN, etc.)
- **Debug app identity isolation** — `.dev` suffix on ApplicationId in Debug builds
- **DevFlow agent** enabled in Debug builds via `builder.AddMauiDevFlowAgent()`

## Adding a New App

1. Create `src/apps/NewApp/` — copy scaffold from VoxNotes, update namespaces and config
2. Create `src/tests/NewApp.Tests/`
3. Add both to `DinoTrike.MauiApps.sln`
4. CI discovers it automatically via matrix strategy

## CI/CD

- `deploy.yml` — builds Android APK on claude/feature branches (parameterized per-app)
- `pr.yml` — discovers all apps, builds + unit tests + Maestro E2E + Supabase diff
- `release.yml` — signed AAB/IPA on version tags (parameterized per-app)
