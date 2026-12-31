![Signaryx](https://raw.githubusercontent.com/SlimAhmad/Signaryx.Core/main/Documentation/Signaryx.Core/Images/banner.png)

# Signaryx

Signaryx is a free, vendor-independent .NET library for signing documents. It covers electronic
signatures (drawn, typed, uploaded, multi-party) and cryptographic PDF signatures. It is built to
[The Standard](https://github.com/hassanhabib/The-Standard).

> Signaryx is in early development. Its packages will be on
> [NuGet](https://www.nuget.org/packages?q=Signaryx) from version 0.1.0; until then, build it from source. The section
> below lists what works today.

## What works today

- Store documents as versions that never change, on SQL Server or PostgreSQL. Their files go in a local folder or in
  Azure Blob Storage.
- Save a person's signature, approve a document with it, and get back a stamped version of the PDF.
- Approve a document and send the stamped version to the other people to sign, in one call.
- Run a signing session for several people, in order or at the same time, with declines, cancelling and an
  audit trail.
- Ask a signer to confirm a one-time code before signing or declining.
- Remind the people whose turn it is to sign, and close sessions whose expiration date has passed.
- Draw each person's signature in its place on the PDF, and store the signed PDF as a new version.
- Seal the signed PDF with your certificate and a trusted timestamp, so that any later change is detected, and
  check the certificate signatures in a PDF.
- Let DocuSeal collect the signatures instead, with your own DocuSeal account.
- Let people sign over HTTP through ready-made ASP.NET Core endpoints, with a link that expires.
- Put ready-made Blazor components in your web application to send, sign, approve and follow documents.
- Let people read and sign inside your own Avalonia or .NET MAUI app, on desktop or mobile.

## Use it

Reference `Signaryx.SqlServer` or `Signaryx.PostgreSql`. Each brings in `Signaryx`, which holds everything else this
example needs. Then set it up where your application registers its services:

```csharp
using Signaryx;

builder.Services.AddSignaryx()
    .UsePostgreSql(connectionString)
    .UseFileSystem("/var/signaryx");
```

Inject `ISignaryxClient` wherever you need it. One client serves the whole application.

When the application starts, Signaryx applies missing database migrations, so its database user must be allowed to
change tables. A missing setting or an unreachable database stops the application at that point.

These calls choose the rest. All of them are optional:

| Call | Purpose | Package |
|---|---|---|
| `UseSqlServer` | SQL Server instead of PostgreSQL | `Signaryx.SqlServer` |
| `UseAzureBlobs` | Files in Azure instead of a local folder | `Signaryx.AzureBlobs` |
| `UsePdfSeal` | [Seals signed PDFs](#seal-signed-pdfs-with-a-certificate) with your certificate | `Signaryx` |
| `UseSigningCodeSender` | Sends [one-time codes](#ask-a-signer-for-a-one-time-code) | `Signaryx` |
| `UseSigningReminderSender` | Sends [reminders](#remind-signers-and-close-expired-sessions) | `Signaryx` |
| `AddDocuSeal` | Lets [DocuSeal](#sign-through-docuseal) collect signatures | `Signaryx` |
| `AddEndpoints` | Lets people [sign over HTTP](#let-people-sign-over-http) | `Signaryx.AspNetCore` |
| `AddComponents` | Adds [Blazor components](#show-signaryx-in-a-blazor-app) | `Signaryx.Blazor` |
| `UseStorage`, `UseFileStorage`, `UsePdfEngine`, `UseSigningProvider` | Your own implementation of a contract | `Signaryx` |

An application without dependency injection can create a `SignaryxClient` itself and share it.

To keep the files in Azure Blob Storage instead of a local folder, reference `Signaryx.AzureBlobs` and choose a
container. This example signs in with [Azure.Identity](https://www.nuget.org/packages/Azure.Identity), so there is no
key to store:

```csharp
var blobContainerClient = new BlobContainerClient(
    new Uri("https://<account>.blob.core.windows.net/<container>"),
    new DefaultAzureCredential());

builder.Services.AddSignaryx()
    .UsePostgreSql(connectionString)
    .UseAzureBlobs(blobContainerClient);
```

A connection string works too: `new BlobContainerClient(blobConnectionString, "<container>")`. Create the container first,
and keep it private. The identity needs the `Storage Blob Data Contributor` role on it. Changing from one storage to the
other doesn't move the files that are already stored.

One call stores a PDF and opens it for people to sign:

```csharp
var signer = new InvitedSigner
{
    Name = "Ada Obi",
    Email = "ada@example.com",
    Places = [new SignaturePlace { Left = 0.1, Top = 0.8 }]
};

SigningSession sentSession = await signaryxClient.SigningInvitations.SendDocumentAsync(
    new SigningInvitation
    {
        TenantId = tenantId,
        DocumentName = "Offer letter.pdf",
        Content = pdfStream,
        SentBy = "hr@example.com",
        Signers = [signer]
    },
    cancellationToken);
```

When Ada signs, pass on their signature and create the signed PDF:

```csharp
await signaryxClient.SigningSessions.SignDocumentAsync(
    new SigningAction
    {
        TenantId = tenantId,
        SigningSessionId = sentSession.Id,
        ParticipantId = signer.Id,
        ActorId = signer.Email
    },
    signatureImage,
    cancellationToken);

Document signedDocument = await signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
    tenantId, sentSession.Id, cancellationToken);

await using Stream signedPdf =
    await signaryxClient.Documents.RetrieveDocumentContentAsync(signedDocument, cancellationToken);
```

- `Left` and `Top` are fractions of the page, from its top left corner. A place is on page 1, 0.3 wide and 0.08 high,
  unless you set `PageNumber`, `Width` and `Height`.
- Everyone can sign at the same time. Set `SigningOrder` to have people sign one after another.
- Optional settings are `ExpirationDate`, `RequiresCode` for a [one-time code](#ask-a-signer-for-a-one-time-code), and
  `ProviderName` to send the document through a vendor, such as [DocuSeal](#sign-through-docuseal).
- Signaryx doesn't email the signers itself. When no vendor is used, your application tells them that it is their turn.
- `pdfStream` must be seekable. If a call fails halfway, send the same `SigningInvitation` object again. The document is
  not stored twice.
- `signatureImage` is a PNG or JPEG of up to 1 MB. A signer without a place can sign too, with `signatureImage: null`,
  and leaves no mark on the PDF.

### Send a document step by step

Use the separate calls when the document is already stored, or to choose every id and date yourself:

```csharp
DateTimeOffset now = DateTimeOffset.UtcNow;
Guid documentId = Guid.NewGuid();

var document = new Document
{
    Id = documentId,
    TenantId = tenantId,
    OriginalDocumentId = documentId,
    Version = 1,
    Name = "Offer letter.pdf",
    ContentType = "application/pdf",
    CreatedDate = now
};

Document storedDocument =
    await signaryxClient.Documents.AddDocumentAsync(document, pdfStream, cancellationToken);

var signingSession = new SigningSession
{
    Id = Guid.NewGuid(),
    TenantId = tenantId,
    DocumentId = storedDocument.Id,
    DocumentHash = storedDocument.Hash,
    Status = SigningSessionStatus.Created,
    ExpirationDate = now.AddDays(7),
    CreatedBy = "hr@example.com",
    CreatedDate = now,
    UpdatedDate = now
};

var participant = new Participant
{
    Id = Guid.NewGuid(),
    TenantId = tenantId,
    SigningSessionId = signingSession.Id,
    Name = "Ada Obi",
    Email = "ada@example.com",
    Role = "Employee",
    SigningOrder = 1,
    Status = ParticipantStatus.Pending,
    CreatedDate = now
};

// The place where the signature is drawn. Positions and sizes are fractions of the page, from its top left corner.
var signatureField = new SignatureField
{
    Id = Guid.NewGuid(),
    TenantId = tenantId,
    SigningSessionId = signingSession.Id,
    ParticipantId = participant.Id,
    PageNumber = 1,
    Left = 0.1,
    Top = 0.8,
    Width = 0.3,
    Height = 0.08,
    CreatedDate = now
};

await signaryxClient.SigningSessions.CreateSigningSessionAsync(
    signingSession, [participant], [signatureField], cancellationToken);

await signaryxClient.SigningSessions.StartSigningSessionAsync(
    new SigningAction
    {
        TenantId = tenantId,
        SigningSessionId = signingSession.Id,
        ActorId = "hr@example.com"
    },
    cancellationToken);
```

The person then signs in the same way as above.

### Approve with a saved signature and send

A manager's signature can be saved once and then applied each time they approve a document. Save it first:

```csharp
SignatureIdentity signatureIdentity =
    await signaryxClient.SignatureIdentities.AddSignatureIdentityAsync(
        new SignatureIdentity
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            UserId = managerId,
            Name = "Ada Obi",
            Title = "Business Development Manager",
            Image = signatureImage,
            EffectiveDate = now,
            CreatedDate = now
        },
        cancellationToken);
```

When the manager approves, one call stamps their signature on the document, stores the result as its next version, and
opens that version for the other people to sign:

```csharp
SigningSession sentSession = await signaryxClient.ApprovedSignings.ApproveAndSendDocumentAsync(
    new ApprovedSigning
    {
        Approval = new Approval
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            DocumentId = storedDocument.Id,
            DocumentHash = storedDocument.Hash,
            SignatureIdentityId = signatureIdentity.Id,
            ApproverId = managerId,
            CreatedDate = now
        },
        Stamp = new PdfStamp { PageNumber = 1, Left = 0.6, Top = 0.8, Width = 0.3, Height = 0.08 },
        SigningSession = signingSession,
        Participants = [participant],
        SignatureFields = [signatureField]
    },
    cancellationToken);
```

`signingSession`, `participant` and `signatureField` are the same as in the step-by-step example, with one difference: set
`signingSession.DocumentId` to a new id. The stamped version gets that id, and Signaryx fills in `DocumentHash`.

- **Confirm who the approver is, and that they may approve, before calling this.** Signaryx checks that the saved
  signature belongs to `ApproverId`, is in effect and is not revoked. It doesn't know your roles.
- Set `ProviderName` on the session to send the stamped version through a vendor, such as
  [DocuSeal](#sign-through-docuseal).
- Signaryx doesn't email the signers itself. When no vendor is used, your application tells them that it is their turn.
- An approval can't be undone. If a later step fails, for example because a signature field is on a missing page,
  correct it and repeat the call with the same ids. The signature is not stamped twice.
- To approve without sending, call `Approvals.ApproveDocumentAsync`. It returns the stamped version.

### Seal signed PDFs with a certificate

Set up a certificate, and `CreateSignedDocumentAsync` seals the PDF after drawing the signatures:

```csharp
builder.Services.AddSignaryx()
    .UsePostgreSql(connectionString)
    .UseFileSystem("/var/signaryx")
    .UsePdfSeal(new PdfSealOptions
    {
        Certificate = certificate,
        IssuerCertificates = [issuerCertificate],
        TimestampServer = new Uri("http://timestamps.example.com")
    });
```

- `certificate` must include its private key. If the key stays in a vault or hardware device, set `Key` to your
  own `IPdfSealKey`, which signs a hash there.
- The seal is your organization's. It shows that the finished PDF has not changed, not that each person signed with
  a certificate of their own.
- Every seal has a trusted timestamp unless `Level` is `PdfSealLevel.Basic`. If the timestamp server can't be
  reached, nothing is stored and the request can be repeated.
- `PdfSealLevel.LongTerm` also puts the proof that the certificate was valid into the PDF, so the seal can still be
  checked after that certificate expires.
- `PdfSealLevel.Archive` adds a second timestamp over that proof. Choose it for documents that must be provable for
  many years, and [renew the seal](#renew-seals-before-they-run-out) in time.
- A signed document that is already stored stays as it is. Adding a certificate later does not seal it.

These settings are in `Signaryx.Abstractions.Pdfs`, so they work with every PDF engine.

List the certificate signatures in a stored PDF, and whether each one is valid:

```csharp
List<PdfSignature> pdfSignatures = await signaryxClient.SignedDocuments.CheckDocumentSignaturesAsync(
    tenantId, signedDocument.Id, cancellationToken);
```

A signature is `Valid`, `Invalid`, or `Unconfirmed` when its certificate can't be traced to a trusted root or its
revocation can't be checked. `StatusReason` says why. The operating system's roots are trusted. Add your own with
`PdfCheckOptions.TrustedRoots`.

### Renew seals before they run out

A seal can be proven only while the certificates behind it are valid. `RenewBeforeDate` says when that ends, and
`RenewSignedDocumentAsync` extends it:

```csharp
DateTimeOffset? renewBeforeDate = pdfSignatures.Min(pdfSignature => pdfSignature.RenewBeforeDate);

if (renewBeforeDate < DateTimeOffset.UtcNow.AddMonths(3))
{
    Document renewedDocument = await signaryxClient.SignedDocuments.RenewSignedDocumentAsync(
        tenantId, signedDocument.Id, cancellationToken);
}
```

- Keep `RenewBeforeDate` with the document in your own database, and let a scheduled job renew the seals that are due.
  Signaryx has no background job for this.
- Nobody signs again. Renewing adds fresh proof and a new timestamp to the end of the PDF, and leaves the rest as it is.
- The result is stored as the document's next version, and from then on it is the session's signed document. The
  earlier version stays.
- Every seal can be renewed, whatever its level, and has the archive level afterwards. The PDF engine needs a timestamp
  server, but not the certificate that made the seal.
- Renew in time. A PDF whose signatures can't be confirmed any more is refused.
- PDFs that DocuSeal signed can be renewed too, if their signatures are `Valid`. Add the issuer to
  `PdfCheckOptions.TrustedRoots` if needed.

### Ask a signer for a one-time code

Implement `ISigningCodeSender` with your own email or text message service:

```csharp
public class EmailSigningCodeSender : ISigningCodeSender
{
    public async ValueTask SendSigningCodeAsync(
        SigningCodeMessage signingCodeMessage,
        CancellationToken cancellationToken = default)
    {
        await SendEmailAsync(
            signingCodeMessage.Email,
            $"Your signing code is {signingCodeMessage.Code}.",
            cancellationToken);
    }
}
```

```csharp
builder.Services.AddSignaryx()
    .UsePostgreSql(connectionString)
    .UseFileSystem("/var/signaryx")
    .UseSigningCodeSender<EmailSigningCodeSender>();
```

The sender is created once for the whole application, so it can't inject scoped services.

Set `RequiresCode = true` on a `Participant` when you create the session. That person can then sign or decline only
after confirming a code. `signingAction` is the same as for signing:

```csharp
DateTimeOffset expirationDate = await signaryxClient.SigningCodes.SendSigningCodeAsync(
    signingAction, cancellationToken);

await signaryxClient.SigningCodes.ConfirmSigningCodeAsync(
    signingAction, enteredCode, cancellationToken);
```

- A code has six digits, works once, and expires after 10 minutes. Sending a new one replaces it.
- After five wrong attempts the code stops working, and the person needs a new one.
- A new code can be sent after one minute, at most 10 times in 24 hours for each participant.
- After confirming a code, the person has 30 minutes to sign or decline.
- Signaryx stores only a salted hash of the code. Don't log the message your sender receives.
- A code shows that the signer can read messages sent to that address. It does not prove who they are.

### Remind signers and close expired sessions

Implement `ISigningReminderSender` in the same way as `ISigningCodeSender`:

```csharp
public class EmailSigningReminderSender : ISigningReminderSender
{
    public async ValueTask SendSigningReminderAsync(
        SigningReminder signingReminder,
        CancellationToken cancellationToken = default)
    {
        await SendEmailAsync(
            signingReminder.Email,
            $"{signingReminder.Name}, a document is waiting for your signature.",
            cancellationToken);
    }
}
```

```csharp
builder.Services.AddSignaryx()
    .UsePostgreSql(connectionString)
    .UseFileSystem("/var/signaryx")
    .UseSigningReminderSender<EmailSigningReminderSender>();
```

Signaryx runs nothing in the background. Run a job like this from your own scheduler, for example once a day for each
tenant:

```csharp
List<SigningSession> openSessions =
    await signaryxClient.SigningSessions.RetrieveSigningSessionsByStatusAsync(
        tenantId, SigningSessionStatus.InProgress, cancellationToken);

foreach (SigningSession openSession in openSessions)
{
    if (openSession.ProviderName is not null)
    {
        await signaryxClient.ProviderSignings.RefreshSigningSessionAsync(
            tenantId, openSession.Id, cancellationToken);
    }
    else if (openSession.ExpirationDate <= DateTimeOffset.UtcNow)
    {
        await signaryxClient.SigningSessions.ExpireSigningSessionAsync(
            new SigningAction
            {
                TenantId = tenantId,
                SigningSessionId = openSession.Id,
                ActorId = "nightly-job"
            },
            cancellationToken);
    }
    else
    {
        await signaryxClient.SigningReminders.RemindSignersAsync(
            tenantId, openSession.Id, cancellationToken);
    }
}
```

- The first case is only for sessions that [DocuSeal](#sign-through-docuseal) handles.
- An expired session can't be signed or declined, even before the job closes it.
- A session that was created but never started has the status `Created`. Run the same check for that status to close
  those too. If DocuSeal was to handle the session, call `ProviderSignings.CancelSigningSessionAsync` instead.
- A person is reminded only when it is their turn, and at most once every 23 hours. The first reminder comes 23 hours
  or more after their turn began, so running the job more often sends nothing extra.
- A reminder that fails to send is not repeated until the next one is due. Handle errors for each session, so that one
  failure doesn't stop the job.

### Sign through DocuSeal

DocuSeal can email the signers and collect their signatures on its own pages. You need a DocuSeal account, or your own
DocuSeal server. DocuSeal charges for its production API, so check
[its prices](https://www.docuseal.com/pricing) first.

> Sending, tracking, declining, cancelling and downloading were tried with a test account on docuseal.com. So were
> webhooks, for a document that one person signed. Webhooks about declining were only tested against a stand-in server.

DocuSeal support is part of `Signaryx`. Add your account:

```csharp
builder.Services.AddSignaryx()
    .UsePostgreSql(connectionString)
    .UseFileSystem("/var/signaryx")
    .AddDocuSeal(new DocuSealAccount
    {
        ApiKey = docuSealApiKey,
        ApiAddress = "https://api.docuseal.com",
        WebhookSecret = docuSealWebhookSecret
    });
```

Keep the key and the secret in a vault or in environment variables. Signaryx never stores them. If each tenant has its
own DocuSeal account, pass a function that finds it:

```csharp
.AddDocuSeal((tenantId, cancellationToken) => FindDocuSealAccountAsync(tenantId, cancellationToken))
```

Set `ProviderName = "DocuSeal"` on the `SigningSession` and create it as usual, with a signature field for every
participant. Then send it. `signingAction` is the same as for starting a session:

```csharp
await signaryxClient.ProviderSignings.SendSigningSessionAsync(signingAction, cancellationToken);
```

Add a webhook in DocuSeal that calls an address of your application, and pass each message on unchanged:

```csharp
SigningSession updatedSession = await signaryxClient.ProviderSignings.ProcessSigningWebhookAsync(
    tenantId,
    new SigningWebhook
    {
        Body = requestBody,
        Headers = requestHeaders
    },
    cancellationToken);
```

Once `updatedSession.Status` is `Completed`, store the signed PDF as the document's next version:

```csharp
Document signedDocument = await signaryxClient.ProviderSignings.CreateSignedDocumentAsync(
    tenantId, updatedSession.Id, cancellationToken);
```

- `RetrieveSigningPageAsync` finds the page on which one participant signs, so that an app can open it. If your account
  has its own domain for signing pages, set `SigningAddress` on `DocuSealAccount`.
- `updatedSession` is null when the message is about something that Signaryx did not send.
- DocuSeal's first message can arrive before `SendSigningSessionAsync` has finished, and is then refused. Answer it with
  an error status, such as 400, so that DocuSeal sends it again.
- `RefreshSigningSessionAsync` asks DocuSeal for the latest state. Call it from your daily job, in case a message
  is lost.
- `CancelSigningSessionAsync` on `ProviderSignings` cancels the request at DocuSeal too.
- DocuSeal checks who the signer is and sends its own reminders. One-time codes and reminders from Signaryx don't apply
  to these sessions, and nobody can sign them inside Signaryx.
- Signaryx stores DocuSeal's PDF as it is. It does not store DocuSeal's own audit log.
- Use separate DocuSeal accounts for testing and production. A message about a session that the database doesn't have
  is refused, and DocuSeal keeps repeating it.

### Let people sign over HTTP

`Signaryx.AspNetCore` adds the endpoints that a signing page or app calls. Add them to the setup:

```csharp
builder.Services.AddSignaryx()
    .UsePostgreSql(connectionString)
    .UseFileSystem("/var/signaryx")
    .AddEndpoints();

WebApplication app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
```

Each signer needs a signer token. Create one with `ISignerTokenService` for each participant of a session that has
started, and put it in the link that you send to that person:

```csharp
string signerToken = await signerTokenService.AddSignerTokenAsync(
    new Signer
    {
        TenantId = tenantId,
        SigningSessionId = signingSession.Id,
        ParticipantId = participant.Id
    },
    expirationDate: DateTimeOffset.UtcNow.AddDays(14),
    cancellationToken);

string signingLink = $"https://app.example.com/sign#{signerToken}";
```

The part after `#` stays in the browser, so the token is not written to web server logs. Your page sends it with every
request as `Authorization: Bearer <signer token>`.

| Request | Purpose | Body |
|---|---|---|
| `GET api/signaryx/v1/signings/current` | What the signer sees: the document's name, whose turn it is, the status, and in `fields` where the signature goes on each page | |
| `GET api/signaryx/v1/signings/current/document` | The PDF. Once everyone has signed, the signed PDF | |
| `GET api/signaryx/v1/signings/current/page` | The address of the signing vendor's page for this signer | |
| `POST api/signaryx/v1/signings/current/codes` | Sends a one-time code | |
| `POST api/signaryx/v1/signings/current/confirmations` | Confirms the code | `{ "code": "123456" }` |
| `POST api/signaryx/v1/signings/current/signatures` | Signs | `{ "image": "<PNG or JPEG in Base64>" }` |
| `POST api/signaryx/v1/signings/current/declines` | Declines | `{ "reason": "..." }` |
| `POST api/signaryx/v1/tenants/{tenantId}/signing-webhooks` | Receives a signing vendor's webhooks | The vendor's message |

A refused request gets 400, 404, 409 or 423, a missing or expired token gets 401, and a failure gets 500.

- **Whoever has the link is treated as the signer**, and can open the document. Set `RequiresCode` on the participant to
  ask for a one-time code before signing. The code does not protect reading the document.
- **A token can't be withdrawn** before it expires. Cancelling the session stops both signing and reading.
- **Keep the keys that protect the tokens.** They come from ASP.NET Core Data Protection. Store them where every server
  can read them and where they survive a restart, or all links stop working.
- **Name your own default sign-in scheme**, as in `AddAuthentication("Cookies")`. ASP.NET Core picks one by itself only
  while there is a single scheme, and this package adds another.
- **Limit requests** for each address, for example with ASP.NET Core's rate limiter.
- **For DocuSeal sessions** the endpoints show the status, the document and the address of DocuSeal's page, where the
  person signs. Whoever has that address can sign, so give it only to that person.

### Show Signaryx in a Blazor app

`Signaryx.Blazor` has the screens for the whole flow. Reference it and add one call to your setup:

```csharp
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddSignaryx()
    .UsePostgreSql(connectionString)
    .UseFileSystem("/var/signaryx")
    .AddComponents();
```

Add the namespace to `_Imports.razor`:

```razor
@using Signaryx.Blazor.Views.Components
```

Then put a component on a page that renders on the server. This page lets the signed-in person sign, and only as
themselves. It assumes that your sign-in confirms email addresses and adds a `tenant_id` claim:

```razor
@page "/sign/{SigningSessionId:guid}"
@rendermode InteractiveServer
@attribute [Authorize]
@using System.Security.Claims
@using Microsoft.AspNetCore.Authorization
@using Microsoft.AspNetCore.Components.Authorization
@using Signaryx.Core.Clients
@using Signaryx.Core.Models.Clients.SigningSessions.Exceptions
@using Signaryx.Core.Models.Services.Foundations.Participants
@inject ISignaryxClient SignaryxClient

@if (participant is not null)
{
    <SigningComponent TenantId="participant.TenantId" SigningSessionId="SigningSessionId"
                      ParticipantId="participant.Id" />
}
else if (isChecked)
{
    <p>You are not asked to sign this document.</p>
}

@code {
    private Participant participant;
    private bool isChecked;

    [Parameter]
    public Guid SigningSessionId { get; set; }

    [CascadingParameter]
    private Task<AuthenticationState> AuthenticationState { get; set; }

    protected override async Task OnInitializedAsync()
    {
        ClaimsPrincipal user = (await AuthenticationState).User;
        Guid tenantId = Guid.Parse(user.FindFirst("tenant_id").Value);
        string email = user.FindFirst(ClaimTypes.Email).Value;

        try
        {
            List<Participant> participants =
                await SignaryxClient.SigningSessions.RetrieveParticipantsAsync(tenantId, SigningSessionId);

            participant = participants.SingleOrDefault(participant =>
                string.Equals(participant.Email, email, StringComparison.OrdinalIgnoreCase));
        }
        catch (SigningSessionClientValidationException)
        {
            // There is no such agreement in this person's tenant.
        }

        isChecked = true;
    }
}
```

`[Authorize]` needs `AuthorizeRouteView` in your router and `AddCascadingAuthenticationState()` in your setup, as in
Blazor's project template with accounts.

| Component | What people do with it | Tells your page |
|---|---|---|
| `AgreementComponent` | Choose a PDF and its signers, place the signatures, and send it | `OnSent` |
| `SigningComponent` | Read a document, confirm a one-time code, then sign or decline | `OnCodeSent`, `OnAnswered` |
| `TrackingComponent` | Follow who signed, read the audit trail, send reminders or cancel | `OnStatusRead`, `OnReminded` |
| `SignedDocumentComponent` | Create the signed PDF, check its seal and download it | `OnCreated` |
| `SavedSignatureComponent` | Draw, type or upload a signature and save it for approvals | `OnSaved` |
| `ApprovalComponent` | Place a saved signature on a document and approve it | `OnApproved` |

- **Confirm who the person is, and what they may do, before you show a component.** It acts for the `TenantId`,
  `ParticipantId`, `SenderId`, `ActorId`, `UserId` or `ApproverId` that your page passes. Take these from the signed-in
  user, never from the address of the page.
- The components need interactive server rendering. They don't work in Blazor WebAssembly, because they call Signaryx
  directly. For an app on the signer's device, use the [HTTP endpoints](#let-people-sign-over-http).
- `ProviderName="DocuSeal"` on `AgreementComponent` sends the document through DocuSeal. `SigningComponent` then links to
  DocuSeal's page.
- `AgreementComponent` gives people 7 days to sign and accepts PDFs of up to 10 MB. Change this with `DaysToSign` and
  `MaximumDocumentSize`.
- `SigningComponent` records `IpAddress` and `UserAgent` in the audit trail if you pass them.
- Nobody can send, sign or approve a PDF that can't be shown to them.
- The texts are in English only.

The styles arrive through your application's own `<application name>.styles.css`, which Blazor's project template already
links. To use your own colours, set any of these variables:

```css
:root {
    --signaryx-accent: #1f4fd8;
    --signaryx-ink: #16213a;
    --signaryx-line: #d6dce8;
}
```

The others are `--signaryx-quiet`, `--signaryx-good`, `--signaryx-warn`, `--signaryx-bad`, and
`--signaryx-signer-1` to `--signaryx-signer-3`.

### Let people sign inside an Avalonia app

`Signaryx.Avalonia` has the whole signing screen as one control. The app talks only to your API, which hosts the
endpoints of `Signaryx.AspNetCore`. Give the control the address of the API and the token from the person's link:

```xml
<signaryx:SigningPage xmlns:signaryx="using:Signaryx.Avalonia.Views.Pages" x:Name="SigningPage" />
```

```csharp
SigningPage.SigningChanged += (_, signingView) => ShowProgress(signingView.State);

SigningPage.Configuration = new SigningConfiguration
{
    ApiAddress = new Uri("https://api.example.com"),
    SignerToken = signerToken
};
```

![A person signs an offer letter inside an Avalonia app](https://raw.githubusercontent.com/SlimAhmad/Signaryx.Core/main/Documentation/Signaryx.Core/Images/avalonia-sign.png)

The person reads the document, confirms a one-time code if you ask for one, and then draws or types a signature, or
declines with a reason. A "Sign here" box on the page shows where the signature goes. To draw a signature on a screen
of your own, use `SignaturePad` and its `ToPng` method.

- **For DocuSeal sessions** it shows DocuSeal's page inside the app, with a link to open it in the browser. Set
  `UsesBrowser` to always use the browser.
- **On Linux**, showing that page inside the app needs WebKitGTK, such as the package `libwebkit2gtk-4.1-0`. Without it
  the screen offers only the browser.
- **The address must start with `https`**, except on the same device.
- **Keep the token out of logs and settings files.** Whoever has it can read the document and sign.
- **Its texts are in English only** for now. It follows your app's theme.
- **Tried on Linux, Windows and an Android phone**, not yet on macOS or iOS.

### Let people sign inside a .NET MAUI app

`Signaryx.Maui` has the same signing screen as a page. Give it the address of your API and the token from the person's
link, and open it:

```csharp
var signingPage = new SigningPage
{
    Title = "Sign a document",

    Configuration = new SigningConfiguration
    {
        ApiAddress = new Uri("https://api.example.com"),
        SignerToken = signerToken
    }
};

signingPage.SigningChanged += (_, signingView) => ShowProgress(signingView.State);
await Navigation.PushAsync(signingPage);
```

![A person signs an offer letter inside a .NET MAUI app](https://raw.githubusercontent.com/SlimAhmad/Signaryx.Core/main/Documentation/Signaryx.Core/Images/maui-sign.png)

The points above about DocuSeal, `https`, the token and English texts apply here too. `SignaturePad` is there as well.

- **On Android**, the app needs Android 12 (API level 31) or later. To let it open the browser, add this to its
  manifest:

  ```xml
  <queries>
    <intent>
      <action android:name="android.intent.action.VIEW" />
      <data android:scheme="https" />
    </intent>
  </queries>
  ```

- **Tried on an Android phone and emulator**, not yet on iOS, macOS or Windows. DocuSeal's page inside the app hasn't
  been tried yet.

### What your application must do

Before calling Signaryx, your application must:

- **Confirm who the person is.** Signaryx records the signer or approver it is given.
- **Decide who may ask for a code.** Signaryx sends a code to whichever participant the request names.
- **Check the tenant of a document it retrieves.** `RetrieveDocumentByIdAsync` returns the document whatever its
  `TenantId` is.

The [threat model](https://github.com/SlimAhmad/Signaryx.Core/blob/main/Documentation/Signaryx.Core/Signaryx.Core.ThreatModel.md)
lists the rest, such as limiting uploads and requests, and the risks that remain.

Each client throws three kinds of exception, such as `SigningSessionClientValidationException`:

| Exception | Meaning |
|---|---|
| `...ClientValidationException` | The request is refused. `InnerException.Data` says which values are wrong, if any. |
| `...ClientDependencyException` | The database, file storage, PDF engine, signing vendor, code sender or reminder sender failed. |
| `...ClientServiceException` | Something unexpected failed. |

If another request changed the same session at the same moment, the later one is refused with a validation
exception and can be repeated.

## Samples

`Signaryx.Samples.Blazor` is a small web application that uses the whole library: placing signatures, several signers,
one-time codes, reminders, declines, the audit trail, the sealed PDF and its certificate check, approvals with a saved
signature, and DocuSeal. Its pages are built from the components of
[Signaryx.Blazor](#show-signaryx-in-a-blazor-app).

Choose who signs, in what order, and where. Click the page to place a signature, drag its box to move it, and drag the
corner to resize it:

![Two signers and the places for their signatures on an offer letter](https://raw.githubusercontent.com/SlimAhmad/Signaryx.Core/main/Documentation/Signaryx.Core/Images/place-signatures.png)

Each person draws, types or uploads a signature:

![A signer draws a signature next to the document](https://raw.githubusercontent.com/SlimAhmad/Signaryx.Core/main/Documentation/Signaryx.Core/Images/draw-signature.png)

Follow who signed, with an audit trail:

![A completed agreement with both signers and its audit trail](https://raw.githubusercontent.com/SlimAhmad/Signaryx.Core/main/Documentation/Signaryx.Core/Images/audit-trail.png)

Get the sealed PDF and check its certificate signature. This one was sealed with a test certificate:

![The signed offer letter and a valid certificate check](https://raw.githubusercontent.com/SlimAhmad/Signaryx.Core/main/Documentation/Signaryx.Core/Images/sealed-pdf.png)

It needs a database:

```
docker run -d --name signaryx-sample -p 5432:5432 -e POSTGRES_PASSWORD=<password> postgres:17
export ConnectionStrings__Signaryx="Host=localhost;Database=signaryx;Username=postgres;Password=<password>"
dotnet run --project Signaryx.Samples.Blazor
```

Then open http://localhost:5080. To use SQL Server, set `Signaryx__Database` to `SqlServer` and change the connection
string.

- It seals with a certificate made for the sample, without a timestamp. To use your own, set
  `Signaryx__Seal__CertificatePath` (a PEM file with the certificate and its key), `Signaryx__Seal__IssuerPath` and
  `Signaryx__Seal__TimestampServer`.
- The DocuSeal page needs `Signaryx__DocuSeal__ApiKey`. DocuSeal then emails the signers you enter.
- It has no sign-in, and it shows one-time codes on the page instead of emailing them. Never put it on the internet.

### Sample Avalonia app

`Signaryx.Samples.Avalonia` is a desktop app with nothing but the signing screen. It needs the address of an API that
hosts the endpoints of `Signaryx.AspNetCore`, and a signer token that this API created. Enter both when it starts, or
set them before:

```
export SIGNARYX_API_ADDRESS="https://localhost:5001"
export SIGNARYX_SIGNER_TOKEN="<signer token>"
dotnet run --project Signaryx.Samples.Avalonia
```

### Sample .NET MAUI app

`Signaryx.Samples.Maui` is an Android app that asks for the same address and signer token, and then opens the signing
screen. It isn't part of `Signaryx.slnx`, because it needs the Android SDK and a workload:

```
dotnet workload install maui-android
dotnet build Signaryx.Samples.Maui -t:Run
```

An API on your computer must use a certificate that the phone trusts. To use `http://127.0.0.1:<port>` instead, first
run `adb reverse tcp:<port> tcp:<port>`.

### Sample API

`Signaryx.Samples.Api` is a small API that sends a PDF for signing through DocuSeal and receives DocuSeal's webhooks. It
is built in the layers of The Standard: brokers, foundation services, an orchestration service and controllers.

It needs Docker, which runs its database, and a DocuSeal API key. Set its three secrets once. The first is a key that
you make up, and callers send it in the `X-Api-Key` header. The last comes from DocuSeal in the next section, so any text
will do until then:

```
cd Signaryx.Samples.Api.AppHost
dotnet user-secrets set "Parameters:api-key" "<a key you choose>"
dotnet user-secrets set "Parameters:docuseal-api-key" "<your DocuSeal API key>"
dotnet user-secrets set "Parameters:docuseal-webhook-secret" "none yet"
dotnet run
```

The API is then at http://localhost:5090. Send a PDF, and DocuSeal emails each signer a link:

```
curl -H "X-Api-Key: <your key>" -F "File=@offer.pdf" \
  -F "Signers[0].Name=Ada" -F "Signers[0].Email=ada@example.com" \
  http://localhost:5090/api/v1/signings
```

| Request | Purpose |
|---|---|
| `POST /api/v1/signings` | Sends a PDF. Signers sign in the order given |
| `GET /api/v1/signings/{id}` | Shows the state that Signaryx knows |
| `PUT /api/v1/signings/{id}/status` | Asks DocuSeal for the latest state |
| `GET /api/v1/signings/{id}/document` | Downloads the signed PDF |
| `POST /api/v1/tenants/{tenantId}/docuseal-webhooks` | Receives DocuSeal's webhooks |

By default a signature goes on page 1. Add `Signers[0].PageNumber`, `Signers[0].Left` and `Signers[0].Top` to move it.
The database is new on each run.

### Receive DocuSeal's webhooks on your computer

DocuSeal needs a public address to send webhooks to. While the API runs, open one with
[cloudflared](https://developers.cloudflare.com/cloudflare-one/networks/connectors/cloudflare-tunnel/do-more-with-tunnels/trycloudflare/),
which needs no account:

```
cloudflared tunnel --url http://localhost:5090
```

Or use [ngrok](https://ngrok.com/download) with your own ngrok account:

```
ngrok http 5090
```

1. In DocuSeal's webhook settings, add
   `https://<the address it prints>/api/v1/tenants/6f0a3c52-5a0c-4b8e-9d0e-2f3b7c1d4e5f/docuseal-webhooks`. The id is the
   sample's only tenant. Choose the `form` and `submission` events.
2. Open the webhook's **Security** settings and copy the signing secret from the **HMAC** tab. It starts with `whsec_`.
   The **Secret** tab is for a header of your own, which the API doesn't use. Save the signing secret in
   `Parameters:docuseal-webhook-secret`, and start the API again.
3. Send a PDF and sign it. `GET /api/v1/signings/{id}` then shows `Completed`, without a call to `/status`.

DocuSeal's first message can arrive before the API has finished sending the PDF. The API then answers 400, and DocuSeal
sends the message again later.

The API refuses a webhook that is not signed with that secret. The address is public while the tunnel runs, so stop the
tunnel when you finish.

## Projects

| Project | Purpose |
|---|---|
| `Signaryx` | The library: contracts, brokers, services and clients, the default PDF engine, file storage in a local folder, and DocuSeal |
| `Signaryx.AspNetCore` | HTTP endpoints for signers and for signing vendors |
| `Signaryx.Avalonia` | Signing screen and signature pad for Avalonia apps |
| `Signaryx.AzureBlobs` | Stores document files in Azure Blob Storage |
| `Signaryx.Blazor` | Components for Blazor web applications: send, sign, follow, approve |
| `Signaryx.Maui` | Signing screen and signature pad for .NET MAUI apps |
| `Signaryx.PostgreSql` | PostgreSQL storage provider and its migrations |
| `Signaryx.SqlServer` | SQL Server storage provider and its migrations |
| `Signaryx.AspNetCore.Tests.Unit` | Unit tests for the HTTP endpoints and their services |
| `Signaryx.Avalonia.Tests.Unit` | Unit tests for the signing screen and its services |
| `Signaryx.Blazor.Tests.Unit` | Unit tests for the Blazor components and their view services |
| `Signaryx.Core.Tests.Unit` | Unit tests, including the service dependency rules and the rules that keep the parts of `Signaryx` apart |
| `Signaryx.Core.Tests.Acceptance` | Acceptance tests that use the library through its public client |
| `Signaryx.Core.Tests.AppHost` | .NET Aspire host that starts the databases and the Azure Storage emulator the acceptance tests need |
| `Signaryx.Maui.Tests.Unit` | Unit tests for the .NET MAUI signing screen and its services |
| `Signaryx.Samples.Api` | Sample API that receives DocuSeal's webhooks |
| `Signaryx.Samples.Api.AppHost` | .NET Aspire host that starts the sample API and its database |
| `Signaryx.Samples.Api.Tests.Unit` | Unit tests for the sample API |
| `Signaryx.Samples.Api.Tests.Acceptance` | Acceptance tests that call the sample API, with a stand-in for DocuSeal |
| `Signaryx.Samples.Avalonia` | Sample desktop app with the signing screen |
| `Signaryx.Samples.Blazor` | Sample web application |
| `Signaryx.Samples.Blazor.Tests.Unit` | Unit tests for the sample's own view services and component |
| `Signaryx.Samples.Maui` | Sample Android app with the signing screen. Not in the solution |
| `Signaryx.Infrastructure` | Generates the GitHub workflows |

The architecture is described in
[Signaryx.Core.Design.md](https://github.com/SlimAhmad/Signaryx.Core/blob/main/Documentation/Signaryx.Core/Signaryx.Core.Design.md).

## Build and test

You need the .NET 11 SDK. The acceptance tests also need Docker running, because Aspire starts SQL Server,
PostgreSQL and Azurite, the Azure Storage emulator, in containers for them.

```
dotnet build Signaryx.slnx
dotnet test Signaryx.slnx
```

To change a workflow, edit `Signaryx.Infrastructure/Services/ScriptGenerationService.cs`, then run the
project from its output folder:

```
dotnet build Signaryx.Infrastructure
cd Signaryx.Infrastructure/bin/Debug/net11.0
dotnet Signaryx.Infrastructure.dll
```

## Publish the packages

Every package has the same version. `Signaryx.SqlServer` and `Signaryx.PostgreSql` accept only the
`Signaryx` of their own version, because they use its internals.

The `Release` workflow publishes them. It runs only when a tag that starts with `v` is pushed, never on a merge. It
checks that the tag is on `main` and matches the version of every package, runs all tests, and then pushes the packages
it tested.

Set it up once:

1. On GitHub, open Settings, Environments and create `nuget`. Add yourself as a required reviewer, so that nothing is
   published until you approve it, and add the environment secret `NUGET_USER` with your nuget.org username.
2. On nuget.org, open Trusted Publishing under your username and add a policy with this repository's owner and name,
   the workflow file `release.yml` and the environment `nuget`. No API key is stored anywhere.

For each release:

1. Set the new version in every packable project and merge it to `main`.
2. On GitHub, create a release with a new tag for that version, such as `v0.1.0`, on `main`.
3. Approve the `Publish to NuGet` job. A published version can be hidden, but never replaced or deleted.

## Vendor licences

Signaryx ships no vendor keys. An adapter for a licensed product takes the user's own key.

## Licence

[MIT](https://github.com/SlimAhmad/Signaryx.Core/blob/main/LICENSE)
