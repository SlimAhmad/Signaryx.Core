# 1. Default PDF engine

Status: accepted, 2026-12-22

## Decision

The default PDF engine uses two libraries, and the namespace `Signaryx.Core` uses neither. Since
[decision 2](0002-fewer-packages.md) they come with the package `Signaryx`:

| Job | Library | Licence |
|---|---|---|
| Stamping signatures and creating signature fields, before anyone signs | PDFsharp 6.2.4 | MIT |
| Digital signing, timestamps and validation | SimpleSign.PAdES 0.19.0 | MIT |

Both versions are pinned exactly. PDFsharp 6.5.0 and later is AGPL or commercial, so it must not be upgraded
past the MIT releases.

## Evidence

The trial stamped a PDF, had a company sign it with an RSA key, then had a candidate sign with an ECDSA key held
outside the engine. It used a test certificate authority and a local timestamp server, and ran on a PDF made by
Chromium and on one made by PDFsharp.

| Check | Result |
|---|---|
| Company signature with timestamp and revocation data (PAdES B-LT) | Reached the requested level |
| Candidate signature with archive timestamp (PAdES B-LTA) | Reached the requested level, earlier bytes unchanged |
| Validation by SimpleSign, pyHanko 0.38.2 and Poppler `pdfsig` 24.02 | All accept both signatures |
| One byte changed after signing | All reject it |
| Visible content appended after signing | SimpleSign (strict policy) and pyHanko reject it; `pdfsig` does not notice |
| PDF stamped again after signing | SimpleSign and `pdfsig` reject it |
| Cancelled before or during signing | Stops with `OperationCanceledException` |
| Timestamp server down | Throws, and returns no unsigned or downgraded file |

Not tested: Adobe Acrobat, public timestamp authorities and PDF/A.

## Rules the engine must follow

1. **Stamp first, sign last.** PDFsharp rewrites the file, which breaks every signature already in it.
2. **Create every signature field before the first signature**, with `/SigFlags 3` on the form. pyHanko rejects a
   certified document when a visible field, or the flag, is added later.
3. **Validate with a strict policy.** By default SimpleSign only warns about content added after signing and still
   reports the signature as valid. Set `DocMDP`, `FieldMDP`, `SigFieldLock`, `UndefinedChanges` and
   `PdfAnnotationOverlap` to `Fail`.
4. **Reject encrypted PDFs before signing.** SimpleSign 0.19.0 signs them although its documentation says it refuses,
   and the result is damaged. `PdfSignatureInspector` does detect them.
5. **Pin `System.Security.Cryptography.Pkcs`.** PDFsharp 6.2.4 brings in 8.0.1, which has known vulnerabilities.
6. **Place stamps where the reader sees them.** PDFsharp ignores page rotation, the crop box and pages that do not
   start at 0,0, so the engine moves and turns the stamp itself.

## Risks

- SimpleSign is young (first published in May 2026), has few users and still makes breaking changes. The engine is
  behind a contract and has its own tests, and the licence allows a fork.
- The MIT line of PDFsharp is no longer where new versions are released. Stamping is a small part of the engine and can be replaced alone.

## Rejected

- PDFsharp 6.5.0 or later and iText: AGPL or commercial.
- Syncfusion: its licence bars wrappers without written permission.
