# 2. Fewer packages

Status: accepted, 2026-12-31

## Decision

`Signaryx.Abstractions`, `Signaryx.Core`, `Signaryx.Pdf`, `Signaryx.FileSystem` and `Signaryx.DocuSeal` become one
package, `Signaryx`. The databases, `Signaryx.AspNetCore`, `Signaryx.AzureBlobs` and the signing screens stay separate.

## Reasons

- An application had to reference four packages before it could sign anything.
- Almost every application needs the PDF engine and a place for files. DocuSeal support adds no dependency.
- What stays separate brings a large dependency that others don't want: a database driver, the Azure SDK, ASP.NET Core
  or a user interface framework.
- `Signaryx.Blazor` stays separate for the same reason. It needs ASP.NET Core and PDFium.
- Nothing was published yet, so no one has to change their code.

## Consequences

- Every application gets PDFsharp and SimpleSign (both MIT), even if it uses another PDF engine.
- The compiler no longer stops `Core` from using an engine or a vendor. `LayoutRulesTests` does.
- Adapters outside this repository reference `Signaryx` instead of `Signaryx.Abstractions`.
- Namespaces did not change.
