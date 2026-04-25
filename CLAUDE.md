# DinoTrike MAUI Apps

.NET MAUI app factory: scaffold for building mobile apps with Supabase, Sentry, DevFlow, and CI/CD.

## Tech Stack

- **.NET 10** / MAUI (Android, iOS, Mac Catalyst, Windows)
- **CommunityToolkit.Mvvm** — MVVM pattern with source generators
- **CommunityToolkit.Maui** — UI helpers and converters
- **Supabase** (supabase-csharp) — auth, database, storage
- **Sentry.Maui** — error tracking and performance monitoring
- **Microsoft.Maui.DevFlow.Agent** — in-app automation agent (debug builds only)
- **xUnit + Moq** — unit testing
- **Maestro** — E2E testing (platform-agnostic)

## Project Structure

```
src/App/              Main MAUI app
src/App.Tests/        Unit tests (xUnit)
supabase/             Local Supabase config + migrations
.maestro/             E2E smoke tests
.github/workflows/    CI/CD (deploy, pr, release)
```

## Commands

```bash
# Restore and build
dotnet restore
dotnet build -c Debug

# Run on Android
dotnet build src/App/App.csproj -f net10.0-android -t:Run

# Build release APK
dotnet publish src/App/App.csproj -f net10.0-android -c Release -p:AndroidPackageFormat=apk -o ./artifacts

# Run tests
dotnet test src/App.Tests/App.Tests.csproj

# Maestro E2E
maestro test .maestro/smoke.yaml

# Supabase local
supabase start
supabase db diff --use-migra
```

## DevFlow (Debug builds)

DevFlow agent is enabled in Debug builds via `builder.AddMauiDevFlowAgent()`.
Use the `maui` CLI for environment setup:

```bash
dotnet tool install -g Microsoft.Maui.Cli
maui doctor                              # Check environment
maui android sdk install --accept-licenses
maui android emulator create --name dev
maui android emulator start --name dev
```

## Architecture

- **Shell routing** with auth guard (login vs main tabs)
- **DI-first** — all services and view models registered in MauiProgram.cs
- **Debug app identity isolation** — Debug builds use `.dev` suffix on ApplicationId
- **SecureStorage** for session persistence (Supabase sessions)

## CI/CD

- `deploy.yml` — builds Android APK on claude/*/feature/* branches
- `pr.yml` — build + unit tests + Maestro E2E + Supabase diff
- `release.yml` — signed AAB/IPA on version tags

## Conventions

- One ViewModel per Page, injected via constructor DI
- AutomationId on all interactive elements (for Maestro)
- Environment config via `AppSettings.cs` (reads env vars)
