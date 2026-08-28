# Releasing

Maintainer guide for publishing `Formable` to NuGet. Consumers should follow the [README](README.md).

Releases use [NuGet Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing). GitHub Actions exchanges an OIDC token for a short-lived nuget.org key. There is no long-lived API key to store.

Use semver. The published version is the git tag with the leading `v` stripped (`v0.1.0` → `0.1.0`). The `Version` in `src/Formable/Formable.csproj` is overridden by the tag at pack time.

## One-time setup

1. Create a [nuget.org](https://www.nuget.org) account (Formable org, not a personal account).
2. On GitHub, create an Environment named `nuget` on [FormableDocs/formable-dotnet](https://github.com/FormableDocs/formable-dotnet). Add a secret `NUGET_USER` set to your **nuget.org profile name** (not your email).
3. On nuget.org, open your avatar → **Trusted Publishing** → add a policy:

   | Field | Value |
   | ----- | ----- |
   | Repository owner | `FormableDocs` |
   | Repository | `formable-dotnet` |
   | Workflow file | `publish.yml` |
   | Environment | `nuget` |

   Enter the workflow **file name only**. Owner, repo, workflow, and environment must match this repo exactly (case-insensitive).

## Publish a version

```bash
git tag v0.1.0
git push origin v0.1.0
```

That runs `.github/workflows/publish.yml`: test, pack, OIDC login, `dotnet nuget push`. The package is at [nuget.org/packages/Formable](https://www.nuget.org/packages/Formable) after indexing (usually a few minutes).

Do not use a reusable workflow for this job. NuGet binds the OIDC identity to `publish.yml` in this repository.
