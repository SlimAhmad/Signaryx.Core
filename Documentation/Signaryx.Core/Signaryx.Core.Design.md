# Signaryx.Core design

This is the target design. Services are added one operation at a time, test first.

## Packages

| Package | Holds |
|---|---|
| `Signaryx` | Everything an application needs besides a database |
| `Signaryx.SqlServer`, `Signaryx.PostgreSql` | One database each |
| `Signaryx.AspNetCore` | HTTP endpoints for signers and signing vendors |
| `Signaryx.AzureBlobs` | File storage in Azure |
| `Signaryx.Blazor` | Blazor components for sending, signing, following and approving |
| `Signaryx.Avalonia`, `Signaryx.Maui` | The signing screen, one framework each |

The project `Signaryx` has one folder for each part, and a part's namespace is its folder:

| Folder | Holds | May use |
|---|---|---|
| `Abstractions` | Contracts for providers, engines, storage and senders | Nothing else |
| `Core` | Brokers, services, clients and models | `Abstractions` |
| `Pdf` | The default PDF engine | `Abstractions` |
| `FileSystem` | File storage in a local folder | `Abstractions` |
| `DocuSeal` | The DocuSeal signing provider | `Abstractions` |

`LayoutRulesTests` checks the last column on each build. Something gets a package of its own only if it brings a
dependency that many applications don't want. See [decision 2](Decisions/0002-fewer-packages.md).

## Dependency rules

| Layer | Dependencies | Allowed dependency |
|---|---|---|
| Foundations | 1 | An entity broker |
| Processings | 1 | A foundation service |
| Orchestrations | 2 to 3 | All foundation services, or all processing services |
| Coordinations | 2 to 3 | Orchestration services |
| Managements | 2 to 3 | Coordination services |
| UberManagements | 2 to 3 | Management services |

- Calls go down the hierarchy only. A service never calls another service in its own layer.
- The logging and date-time support brokers are allowed in any layer and are not counted. This follows
  The Standard and EventHighway.
- A layer is added only when a flow needs it. No flow needs an UberManagement service today.

`ServiceRulesTests` checks these rules against every service in `Signaryx`, `Signaryx.AspNetCore`,
`Signaryx.Avalonia` and `Signaryx.Maui` on each build. In `Signaryx.Blazor` they
check that every view service uses only brokers. This supports review and does not replace it.

## Services

### Foundations

| Service | Broker |
|---|---|
| `DocumentService` | `IStorageBroker` |
| `SigningSessionService` | `IStorageBroker` |
| `ParticipantService` | `IStorageBroker` |
| `SignatureFieldService` | `IStorageBroker` |
| `SigningCodeService` | `IStorageBroker` |
| `SignatureIdentityService` | `IStorageBroker` |
| `ApprovalService` | `IStorageBroker` |
| `AuditEventService` | `IStorageBroker` |
| `ProviderRequestService` | `IStorageBroker` |
| `FileService` | `IFileBroker` |
| `HashService` | `IHashBroker` |
| `CodeService` | `ICodeBroker` |
| `SigningCodeMessageService` | `ISigningCodeSenderBroker` |
| `SigningReminderService` | `ISigningReminderSenderBroker` |
| `SigningRequestService` | `ISigningProviderBroker` |
| `PdfService` | `IPdfEngineBroker` |

### Processings

| Service | Foundation | Logic |
|---|---|---|
| `SigningSessionProcessingService` | `SigningSessionService` | Allowed status changes, idempotent creation |
| `ParticipantProcessingService` | `ParticipantService` | Signing order, confirmed code check, all-signed check |
| `SignatureIdentityProcessingService` | `SignatureIdentityService` | Adds and revokes a saved signature |
| `AuditEventProcessingService` | `AuditEventService` | Links each audit event to the one before it |

### Orchestrations

| Service | Dependencies | Purpose |
|---|---|---|
| `DocumentOrchestrationService` | Document, File, Hash foundations | Stores each document version with its hash |
| `SigningSessionOrchestrationService` | SigningSession, Participant, AuditEvent processings | Moves a session forward and records it |
| `ProviderRequestOrchestrationService` | ProviderRequest, SignatureField, SigningRequest foundations | Sends a session to a signing vendor once, and follows it |
| `StampingOrchestrationService` | Approval, SignatureIdentity, Pdf foundations | Applies an approved company signature |
| `SignatureFieldOrchestrationService` | SignatureField, Pdf foundations | Saves where participants sign and draws their signatures |
| `SigningCodeOrchestrationService` | SigningCode, Code, SigningCodeMessage foundations | Issues, sends and checks one-time codes |
| `SigningReminderOrchestrationService` | SigningSession, Participant, SigningReminder foundations | Reminds the people whose turn it is |

### Coordinations

| Service | Orchestrations | Purpose |
|---|---|---|
| `SigningRequestCoordinationService` | Document, SigningSession, SignatureField | Checks the document and signatures, then runs its signing session |
| `SigningCompletionCoordinationService` | Document, SigningSession, SignatureField | Creates and stores the signed document |
| `SigningCodeCoordinationService` | SigningSession, SigningCode | Confirms a participant with a one-time code |
| `ApprovalCoordinationService` | Document, Stamping | Records an approval and stores the stamped version |
| `ProviderSigningCoordinationService` | Document, SigningSession, ProviderRequest | Runs a session whose signatures a vendor collects |

Both signing coordinations have three dependencies, so signing vendors have a coordination of their own.

### Managements

| Service | Coordinations | Purpose |
|---|---|---|
| `ApprovedSigningManagementService` | Approval, SigningRequest, ProviderSigning | Approves, stamps, then sends to the other signers |
| `SigningInvitationManagementService` | SigningRequest, ProviderSigning | Stores a PDF, then sends it to its signers |

### Clients

`ISignaryxClient` is the public entry point. Each client under it exposes one service.

| Client | Service |
|---|---|
| `Documents` | `DocumentOrchestrationService` |
| `SignatureIdentities` | `SignatureIdentityProcessingService` |
| `Approvals` | `ApprovalCoordinationService` |
| `SigningSessions` | `SigningRequestCoordinationService` |
| `SigningCodes` | `SigningCodeCoordinationService` |
| `SigningReminders` | `SigningReminderOrchestrationService` |
| `SignedDocuments` | `SigningCompletionCoordinationService` |
| `ProviderSignings` | `ProviderSigningCoordinationService` |
| `ApprovedSignings` | `ApprovedSigningManagementService` |
| `SigningInvitations` | `SigningInvitationManagementService` |

- `AddSignaryx` registers one `SignaryxClient` for the application, and `SignaryxBuilder` chooses what it works with.
  Packages add their own choices as extension methods in the namespace `Signaryx`, so one `using` finds them all.
- The client is created when the application starts, so a missing setting or an unreachable database shows then.
- An application without dependency injection creates one `SignaryxClient` with its database, file storage, PDF engine and, if it uses
  codes, reminders or a signing vendor, their senders and provider, and shares it.
- Every call opens its own dependency injection scope, so two calls never share a database context.
- The constructor applies missing migrations, as EventHighway does.
- A client maps errors to three public exceptions: validation, dependency and service. The services below it have
  already logged the error, so a client does not log.
- `RetrieveDocumentByIdAsync` does not check the tenant. The application must compare `TenantId` itself.

## Web package

`Signaryx.AspNetCore` is a system of its own on top of the public client, with its own brokers, services and
controllers. It uses nothing internal to `Signaryx`.

| Service | Layer | Dependencies |
|---|---|---|
| `DocumentService` | Foundation | `ISignaryxBroker` |
| `SigningSessionService` | Foundation | `ISignaryxBroker` |
| `SigningCodeService` | Foundation | `ISignaryxBroker` |
| `SignerTokenService` | Foundation | `IProtectionBroker` |
| `SigningOrchestrationService` | Orchestration | Document, SigningSession and SigningCode foundations |

`SigningsController` and `SigningWebhooksController` both expose `SigningOrchestrationService`.

- A signer token holds the tenant, the session and the participant, protected and time-limited by ASP.NET Core Data
  Protection. The routes hold no ids, so there is no id in a request to change.
- The signer scheme is used only through its own named policy. It is never merged with the application's default
  policy, and an application's own user can't use a signer endpoint without a signer token.
- The view shows the signer only their own data. It does not name the other participants.
- The document can be read while the session is in progress and after it is completed. After completion, the first
  request creates the signed document if nothing else did.
- Requests are limited to 2 MB, and webhooks to 1 MB. Responses are never cached.
- The webhook endpoint needs no sign-in, because the vendor's signature is checked. It returns no data.
- `page` returns the address of the signing vendor's page, only while the session is in progress.

## Blazor package

`Signaryx.Blazor` is a system of its own on top of the public client, with its own brokers, view services and views. It
runs on the server, inside the application, so it needs no HTTP endpoints. It uses nothing internal to `Signaryx`.

| Component | View service | Broker |
|---|---|---|
| `AgreementComponent` | `AgreementViewService` | `ISignaryxBroker` |
| `SigningComponent` | `SigningViewService` | `ISignaryxBroker` |
| `TrackingComponent` | `TrackingViewService` | `ISignaryxBroker` |
| `SignedDocumentComponent` | `SignedDocumentViewService` | `ISignaryxBroker` |
| `SavedSignatureComponent` | `SavedSignatureViewService` | `ISignaryxBroker` |
| `ApprovalComponent` | `ApprovalViewService` | `ISignaryxBroker` |

- Each component has one view service, and `ServiceRulesTests` checks that. The bases wrap one control each: buttons, text
  boxes, file pickers, the document's pages and `SignaturePad`.
- `AgreementViewService`, `SavedSignatureViewService` and `ApprovalViewService` also use an identifier broker, a support
  broker that only makes new ids.
- The view services are internal. An application that needs more than the components uses `ISignaryxClient`.
- The components take ids and never ask who the person is. The application decides that before it shows them.
- What `SigningComponent` offers is only a hint. Signaryx checks turn, code and status again when the person signs.
- `TrackingComponent` and `SigningComponent` ask the vendor for news only while the session is in progress.
- PDFium draws the pages on the server, away from the circuit's own work. A PDF it can't draw can't be sent, signed or
  approved.
- Scripts exist only for what .NET can't do in a browser: drawing, dragging and reading the canvas. Each belongs to one
  base and loads when it is needed.

## Avalonia package

`Signaryx.Avalonia` runs on the signer's device. It knows the endpoints of `Signaryx.AspNetCore` and nothing else of
Signaryx, so no database address, vendor key or certificate can reach that device.

| Service | Layer | Dependencies |
|---|---|---|
| `SigningService` | Foundation | `ISigningApiBroker` |
| `DocumentPageService` | Foundation | `IPdfBroker` |
| `SigningViewOrchestrationService` | Orchestration | Signing and DocumentPage foundations |

| Views | Purpose |
|---|---|
| Bases | Wrap one control each: buttons, text boxes, the document's pages, the web page and `SignaturePad` |
| `SigningComponent` | The signing screen. It depends only on `SigningViewOrchestrationService` |
| `SigningPage` | Public. Builds the component for a `SigningConfiguration` |

- Nobody can sign a document that the screen couldn't show.
- PDFtoImage draws the pages. It is pinned to 5.2.1, because later versions need SkiaSharp 4 and Avalonia 12 uses 3.
- Where the web view is missing, the vendor's page opens in the browser. The screen then asks the person to come back
  and checks the status.

## .NET MAUI package

`Signaryx.Maui` has the same services and views for .NET MAUI. The two packages share no code, so neither depends on the
other's framework. The differences are:

- `SigningPage` is a page that the app opens, not a control.
- The package targets plain .NET, so building it needs no MAUI workload. The app brings the parts for its platform.
- The screen checks the status again when the person returns to the app.
- While the screen is busy it blocks touches instead of disabling the name box, whose text would stay gray on Android.

## Providers

Signing providers, PDF engines and databases are plugged in through contracts in
`Signaryx.Abstractions`. Core reaches each one through a broker.

The default PDF engine and the rules it must follow are in
[decision 1](Decisions/0001-pdf-engine.md).

`Signaryx` ships no database engine. As in EventHighway, a storage provider package supplies the
engine, its migrations and the meaning of its error codes. `Signaryx.SqlServer` and `Signaryx.PostgreSql`
report the same exceptions for the same problem, so services never need to know which one is in use.

## Documents

- Each `Document` row is one version of a document and is never changed. Stamping or signing adds a new row.
- `OriginalDocumentId` groups the versions. Version 1 points to itself. The database allows each version
  number once per document.
- The row holds the file's reference, size and SHA-256 hash. The file itself is stored through `IFileBroker`.
- `TenantId` says who owns the document.
- A later version is accepted only if the original document belongs to the same tenant and the number is the next one.
- `DocumentOrchestrationService` hashes the content, saves the file, then adds the row. The file path is
  `{TenantId}/{Id}/{Hash}`, so a retry after a failed row writes the same file again and never a second copy.
  If nobody retries, the file stays behind without a row.
- `IFileStorageProvider` keeps the files. `Signaryx.FileSystem` uses a local folder, and `Signaryx.AzureBlobs` a container
  in Azure Blob Storage. The application creates the container and brings the client that signs in to it. A file is read
  whole when it is opened, so that a lost connection is reported as a storage failure.

To add a migration, install `dotnet-ef` and run it for every storage provider:

```
dotnet ef migrations add <Name> --project Signaryx.SqlServer --startup-project Signaryx.SqlServer
dotnet ef migrations add <Name> --project Signaryx.PostgreSql --startup-project Signaryx.PostgreSql
```

## Saved signatures and approvals

- A `SignatureIdentity` row is one person's saved signature, with its image. A new signature is a new row, so
  an old approval always points to the image it used.
- The only change a saved signature accepts is being revoked, once and with the current time. It can't be undone,
  and earlier approvals keep their signature. Revoking it again returns the first revocation.
- An `Approval` row records who approved which document version, its hash, the signature used and when. The
  database allows one approval per document version, so a changed document needs a new one.
- `StampingOrchestrationService` stamps only if the approver owns the signature, both belong to the same tenant,
  and the signature is effective and not revoked. It records the approval before stamping.
- Repeating the same approval adds no second approval. If the stamped version was not stored, it is stamped again. If it
  was, that version is returned as it is, even if the repeated request asks for another position.
  Approving the same version with other details is refused.
- `ApprovalCoordinationService` refuses an approval whose hash or tenant does not match the stored document, then
  stamps that document and stores the result as its next version. The original version stays as it was.
- `DocumentOrchestrationService` hashes a stored file again when it opens it, and refuses a file that changed.
- A version that already has a newer one can't be approved. This is checked before the approval is recorded.
- The application must confirm who the approver is before calling Signaryx.

### Approving and sending in one request

- `ApprovedSigningManagementService` approves and stamps the document, creates a session for the stamped version, then
  starts it. A session with a `ProviderName` is sent to that vendor instead.
- The application chooses the stamped version's id and puts it in `SigningSession.DocumentId`. That is what makes the
  request repeatable. Signaryx fills in `DocumentHash`, because the hash is not known before stamping.
- An approval can't be undone, so missing parts, another tenant and a reused id are refused before it is recorded.
  Problems with the participants or signature fields are found afterwards. Correct them and repeat the request.
- `CreatedBy` of the session is recorded as the person who started it.
- The approval itself is in the `Approvals` table, not in the session's audit trail.

### Sending a document in one request

- `SigningInvitationManagementService` stores the PDF, creates a session for it and starts it, or sends it to the vendor
  in `ProviderName`. It fills in the tenant, dates, versions and statuses that the separate calls ask for.
- The ids are chosen when the `SigningInvitation`, its signers and their places are created. Sending the same object
  again is therefore safe.
- A repeated request reuses the stored document if the tenant and the content's hash are the same, and is refused
  otherwise. A changed PDF therefore needs a new invitation.
- Missing parts are refused before the document is stored. Problems with a signer's details or place are found
  afterwards. Correct them and repeat the request.
- `SentBy` is recorded as the person who created and started the session.

## Signing sessions

- A `SigningSession` asks one or more participants to sign one document version, identified by its hash.
  It moves from Created to InProgress, then to Completed, Declined, Expired or Cancelled. A session past its
  expiration date can't be started, signed or declined, whether or not its status is Expired yet.
- Participants sign in `SigningOrder`. Those with the same number can sign at the same time. The last signature
  completes the session, and one decline closes it.
- A status is only saved if it has not changed since it was read. A request that loses such a race is refused
  and can be repeated.
- Each step saves the status first, then the audit event. Repeating a request that stopped halfway finishes it and
  records nothing twice.
- `SessionCreated` is recorded last when a session is created, so a session without it can't be started.
- `SigningRequestCoordinationService` creates a session only if the document exists, belongs to the same tenant,
  has the same hash, and its stored file has not changed.
- The application must confirm who the participant is before calling Signaryx.

### Signatures on the PDF

- A `SignatureField` is a place where one participant's signature is drawn: a page, and a position and size as
  fractions of the page. A participant can have several, or none.
- Creating a session tries every field on the real PDF with a blank image. A missing page, or a file that can't be
  stamped, is found before anyone is asked to sign. This also protects sessions that a vendor handles: DocuSeal itself
  accepts a field on a missing page, and then completes without a visible signature.
- Fields are saved after the session, and only while it is Created. If creating a session fails, repeat the request
  before starting the session, because its fields may be missing.
- Signing tries the participant's image on the real PDF, records the signature, then saves the image in the
  participant's fields. If the last step fails, repeating the request saves the image. A field keeps its first image.
- The PDF is not changed while people sign. `SigningCompletionCoordinationService` draws every signature on the file
  that people signed, once the session is completed, and stores the result as the next version.
- The signed document has the `SigningSessionId` of its session, so repeating the request returns the same document.
  Only Signaryx sets it, so no other document can pass for the signed one. If two requests
  run at the same moment, one can be refused and can be repeated.
- The image is not part of the audit trail. The trail proves who signed and which file, not what the signature looks
  like. The seal below covers the finished PDF, images included.

### Sealing the signed PDF

- The application gives its certificate to the PDF engine. No certificate or key reaches Core or the
  database.
- `SigningCompletionCoordinationService` asks the engine whether it can seal. If it can, it stamps first and seals
  last, because any later change to the file would break the seal.
- A session without signature fields is sealed too, if its document's content type is `application/pdf`. Otherwise
  its original document is returned.
- A PDF is never stored with a weaker seal than the application asked for. If the timestamp server is down, nothing
  is stored and the request can be repeated.
- The signed version is looked up before anything else is decided. A stored document therefore stays the same when a
  certificate is added, replaced or removed.
- A PDF that an earlier signature locked can't be sealed or stamped, and the request is refused.
- The first seal allows no later changes to the PDF. Checking uses the same strict rule, so a sealed PDF that was
  extended is reported as invalid.
- `CheckDocumentSignaturesAsync` refuses a document of another tenant.

### Renewing a seal

- `IPdfEngine.RenewPdfSealAsync` only adds to the end of the PDF: the evidence for the newest timestamp, then a new
  timestamp over everything (PAdES B-LTA). The signatures inside stay valid, and a seal of any level can be renewed.
- The engine first checks every signature, and refuses a PDF with one that is invalid or unconfirmed. A new timestamp
  would otherwise make it look better proven than it is.
- `PdfSignature.RenewBeforeDate` is the day when the certificate behind the newest trusted timestamp expires. Without
  evidence in the PDF, an earlier expiry of the signer's certificate counts.
- `RenewSignedDocumentAsync` stores the renewed PDF as the next version with an id of its own and the same
  `SigningSessionId`. The newest version for a session is its signed document.
- Renewing an old version again returns the newest one. If two requests renew at the same moment, one is refused,
  because a version number can be used only once. Repeating it returns the renewed document.
- The application decides when to renew. As with reminders, there is no background worker.

### One-time codes

- A participant with `RequiresCode` can sign or decline only within 30 minutes of confirming a code.
  `ParticipantProcessingService` checks this, so no path to signing skips it.
- Codes are sent and checked only for a participant whose turn it is, in a session that is in progress and not
  expired.
- A `SigningCode` row holds a PBKDF2 hash with its own salt. Six digits can still be guessed from a stolen hash, so the
  real protection is the short life, the five attempts and the sending limits.
- The code is stored before it is sent, so a person never receives a code that Signaryx does not know. If sending
  fails, a new code can be requested after a minute.
- Each code has a number per participant, which the database accepts once. Of two sending requests at the same
  moment, only one sends a code.
- An attempt is recorded before its result is returned. Of two attempts at the same moment, only one is recorded and
  the other is refused, so guessing in parallel gives no extra attempts.
- A code is used up before the participant is marked as confirmed. If the second step fails, the person asks for a
  new code.
- The audit trail records a participant's first confirmation. Every code sent and its attempts stay in the
  `SigningCodes` table.
- Without a code sender everything else works, and sending a code reports a dependency error.

### Reminders and expiry

- Signaryx has no background worker, so the application decides when to remind and expire. It finds open sessions by
  status, one tenant at a time.
- `ExpireSigningSessionAsync` works on one session, so one failure doesn't stop the others. It refuses a session that
  is not past its expiration date or is already finished, and can be repeated.
- If the process stops between saving the Expired status and the audit event, repeat the request to add the event.
  Listing sessions in progress no longer finds that session.
- A person is due a reminder 23 hours after the latest of three dates: when the session started, when the last earlier
  signer signed, and when the person was last reminded. 23 hours rather than 24 keeps a daily job from skipping a day.
- `Participant.RemindedDate` is saved before the reminder is sent. If sending fails, that reminder is missed rather
  than sent twice.
- `RemindedDate` is a concurrency token. Of two requests at the same moment, one sends the reminder and the other is
  refused. A person who signs at that exact moment can be refused too, and can repeat the request.
- Reminders are not in the audit trail. A participant holds only the date of the latest one.

### Signing vendors

- `SigningSession.ProviderName` names the vendor and never changes. Signing, declining, reminding, expiring or
  stamping such a session inside Signaryx is refused, so only the vendor's report moves it forward.
- A participant of such a session needs a signature field and can't require a one-time code.
- The session starts in Signaryx before its document is sent. If sending fails, repeat the request.
- A `ProviderRequest` row, with the session's id, is stored before the vendor is called and gets the vendor's reference
  afterwards. A repeated request returns that reference. If the first attempt never finished, a repeat takes over after
  two minutes, and the provider looks for a request that the vendor already accepted before it sends a new one.
- A webhook is never trusted for its content. The provider checks its signature, and Signaryx then asks the vendor for
  the current state. Late, repeated or reordered messages therefore do no harm.
- The address of a signing page is asked from the vendor each time and is never stored or logged.
- Refreshing records signatures in the order in which people signed. The session's own rules about turns still apply.
- Cancelling happens at the vendor first. If the vendor refuses because everyone signed, the session stays open and
  refreshing completes it.
- The vendor's signed PDF is stored unchanged, with the session's id as document id. It is not sealed again, because
  that could break the vendor's own signature.
- Credentials never reach the database. The application gives the provider an account, or a function that finds the
  account of a tenant.
- The completion date of a participant is when Signaryx learned of the signature. The reason for a decline and the
  vendor's audit log are not stored.
- Without a signing provider everything else works, and sending to a vendor reports a dependency error.

### Audit trail

- Each `AuditEvent` holds the hash of the event before it, and its own hash covers all its values except its id.
  Reading the trail checks every link and refuses a trail that was changed.
- This does not catch someone with write access to the database who recalculates every hash, or who removes the
  latest events. Catching that needs a signature or timestamp kept outside the database.
- Don't change what is hashed or its order, because trails already recorded would stop matching.

## Cancellation

- Every asynchronous method on a broker, service or client ends with a `CancellationToken`. Support
  brokers are the exception.
- Services check the token before validating or calling a dependency, and pass it on.
- A cancellation the caller asked for is rethrown as `OperationCanceledException`, not wrapped or logged.
- A cancellation the caller did not ask for is a timeout and becomes a dependency exception. Services tell the two
  apart by the caller's own token, because a vendor client can cancel with a token of its own.
- After a provider accepts a request, saving its reference ignores the caller's token. Otherwise a
  cancelled call could leave a live signing request that Signaryx has no record of.

## Tests

- Unit tests come first, in The Standard's order: logic, validations, exceptions. Each cycle is a
  `-> FAIL` commit followed by a `-> PASS` commit.
- Acceptance tests use only the public client through a `ClientBroker`, against a real database and
  emulated vendor APIs. `ClientBroker` starts them with .NET Aspire from `Signaryx.Core.Tests.AppHost`,
  once per test run.
- The host starts SQL Server and PostgreSQL. Tests that touch the database run against both.
- Providers and engines are tested here too, because they need the real resource.
- The endpoints of `Signaryx.AspNetCore` are tested over HTTP, on a real web server that `ApiBroker` starts.
- The screens of `Signaryx.Avalonia` and `Signaryx.Maui` are tested against the real endpoints, without showing a
  window. `AvaloniaScreenBroker` and `MauiScreenBroker` type and click in place of a person. The .NET MAUI tests don't
  run on a device, so they don't cover how a platform draws the screen.
- `StampingTests` builds `StampingOrchestrationService` itself, to check it apart from storing the document.
- Each branch and pull request covers one operation and is titled `CATEGORY: Description`.
