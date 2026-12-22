# Signaryx

Signaryx is a free, vendor-independent .NET library for signing documents. It covers electronic
signatures (drawn, typed, uploaded, multi-party) and cryptographic PDF signatures. It is built to
[The Standard](https://github.com/hassanhabib/The-Standard).

> Signaryx is at the setup stage. The projects below build, but there is no signing feature yet.

## Projects

| Project | Purpose |
|---|---|
| `Signaryx.Abstractions` | Contracts for signing providers, PDF engines and storage providers |
| `Signaryx.Core` | Brokers, services and clients |
| `Signaryx.FileSystem` | Stores document files in a local folder |
| `Signaryx.Pdf` | Default PDF engine, which stamps images on PDFs |
| `Signaryx.PostgreSql` | PostgreSQL storage provider and its migrations |
| `Signaryx.SqlServer` | SQL Server storage provider and its migrations |
| `Signaryx.Core.Tests.Unit` | Unit tests, including the service dependency rules |
| `Signaryx.Core.Tests.Acceptance` | Acceptance tests that use the library through its public client |
| `Signaryx.Core.Tests.AppHost` | .NET Aspire host that starts the databases the acceptance tests need |
| `Signaryx.Infrastructure` | Generates the GitHub workflows |

The architecture is described in
[Signaryx.Core.Design.md](https://github.com/SlimAhmad/Signaryx.Core/blob/main/Documentation/Signaryx.Core/Signaryx.Core.Design.md).

## Build and test

You need the .NET 10 SDK. The acceptance tests also need Docker running, because Aspire starts SQL Server and
PostgreSQL in containers for them.

```
dotnet build Signaryx.slnx
dotnet test Signaryx.slnx
```

To change a workflow, edit `Signaryx.Infrastructure/Services/ScriptGenerationService.cs`, then run the
project from its output folder:

```
dotnet build Signaryx.Infrastructure
cd Signaryx.Infrastructure/bin/Debug/net10.0
dotnet Signaryx.Infrastructure.dll
```

## Vendor licences

Signaryx ships no vendor keys. An adapter for a licensed product takes the user's own key.

## Licence

[MIT](https://github.com/SlimAhmad/Signaryx.Core/blob/main/LICENSE)
