# Hello World – DevOps demo

A tiny .NET 10 app (web UI + Windows desktop UI) that shows the full path from `git commit` to a versioned, downloadable artifact.

| Stage | What happens | Where |
|-------|--------------|-------|
| Shared logic | Greeting + version info | `src/HelloWorld.Core` |
| Web UI | Minimal API + static HTML page | `src/HelloWorld.Web` |
| Desktop UI | WPF app (Windows only) | `src/HelloWorld.Desktop` |
| Unit tests | xUnit | `tests/HelloWorld.Tests` |
| CI | build → test → package → upload artifact | `.github/workflows/ci.yml` |
| SCA | NuGet vulnerability check + Dependabot | `ci.yml` (job `sca`), `.github/dependabot.yml` |
| SAST | CodeQL for C# and the workflow files | `.github/workflows/codeql.yml` |
| CD / versioning | git tag `vX.Y.Z` → GitHub Release with web + desktop zips | `.github/workflows/release.yml` |

## Run locally

```bash
dotnet run --project src/HelloWorld.Web       # web: open the URL it prints
dotnet run --project src/HelloWorld.Desktop   # desktop: Windows only
dotnet test
```

## Versioning

- Every CI build gets a pre-release version: `0.1.0-ci.<run number>`.
- A release gets its version from the git tag: tag `v1.0.0` → version `1.0.0`.
- The version (plus the commit hash) is stamped into the assembly and shown at the bottom of the UI.

## Demo script

```bash
# 1. Commit + push -> "CI" and "CodeQL" start in the Actions tab
git add .
git commit -m "Initial hello world app with CI/CD"
git push -u origin main

# 2. Make a change on a branch and open a pull request -> checks run on the PR
git switch -c feature/friendlier-greeting
#    e.g. change "Hello" to "Hi" in Greeter.cs -> the unit tests fail -> fix the tests -> green
git commit -am "Make greeting friendlier"
git push -u origin feature/friendlier-greeting

# 3. Release -> "Release" workflow creates a GitHub Release with the web and desktop zips
git switch main && git pull
git tag v1.0.0
git push origin v1.0.0
```

## Running a downloaded artifact

- **Web**: `dotnet HelloWorld.Web.dll` (needs the ASP.NET Core 10 runtime).
- **Desktop**: unzip and double-click `HelloWorld.Desktop.exe` on Windows. It is self-contained, so no .NET install is needed.
  The exe is not code-signed, so Windows SmartScreen may ask for confirmation.

The desktop app is built on Linux runners too (`EnableWindowsTargeting`), it just cannot be *started* on Linux.
