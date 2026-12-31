# Signaryx.Core threat model

This says what Signaryx protects, what it leaves to the application, and which risks remain. It was written after a
review of the code on 23 December 2026. No outside security firm has reviewed Signaryx.

## What is protected

- The stored files, and the proof of who signed which one.
- Each tenant's data, from the other tenants.
- One-time codes, saved signature images, and the names and email addresses of participants.
- The certificate key and the vendor keys, which belong to the application.

## Who is trusted

| Party | Trust |
|---|---|
| The application | Trusted. It signs people in and decides what they may do. |
| Its users, signers included | Not trusted. What they supply is checked: files, images, codes, texts and ids. |
| The signing vendor | Trusted for the signatures it collects, once its key or webhook signature is confirmed. |
| Uploaded PDFs | Not trusted. |
| The database and file storage | Partly trusted. Changes to stored files are detected. Changes to rows are detected only in part. |

## Threats and answers

| Threat | Answer |
|---|---|
| A stored file is changed | Its SHA-256 hash is checked each time it is opened. A changed file is refused. |
| People sign one file and another is shown as signed | A session holds the hash of its document, and is refused if the two differ. |
| Someone adds a document that passes for a signed one | Signed documents carry `SigningSessionId`, which only Signaryx sets. The id of a document proves nothing. |
| A document is attached to another tenant's document | A later version is accepted only for the same tenant, and only with the next number. |
| A tenant reaches another tenant's session, code or signature | These operations take the tenant and refuse anything that belongs to another one. |
| Someone signs for another person | The participant can be required to confirm a one-time code within the 30 minutes before signing. |
| A code is guessed | Five attempts for each code, ten codes a day, ten minutes of life. Parallel attempts are counted. |
| A signer's inbox is flooded | One code a minute and ten a day, also when requests arrive at the same moment. |
| Someone signs twice, out of turn, or after a decline | Each status is saved only if it has not changed since it was read. |
| The audit trail is edited | Each event holds the hash of the one before it, and the trail is checked when it is retrieved. |
| A signed PDF is changed after it leaves Signaryx | The certificate seal shows it. Without a certificate there is no such protection. |
| A PDF makes Signaryx call an internal address | Addresses inside the private network are refused, unless the application listed them. |
| A small image unpacks to gigabytes | Images over 1 MB, and PNG images over 25 megapixels, are refused before they are unpacked. |
| A file reference leads outside the storage folder | The full path is checked, and refused outside the folder. `Signaryx.AzureBlobs` refuses paths that could reach another container. |
| A webhook is forged or repeated | Its HMAC signature and age are checked. Signaryx then asks the vendor for the current state, so the message itself changes nothing. |
| A signer changes ids to reach another signing | With `Signaryx.AspNetCore`, the ids come only from the protected signer token. Changed and expired tokens are refused. |
| An app is taken apart to find secrets | `Signaryx.Avalonia` and `Signaryx.Maui` hold only the address of the API and the signer's own token. |
| A signer token is read on the network | `Signaryx.Avalonia` and `Signaryx.Maui` refuse an address without HTTPS, except on the same device. |
| A person opens a page of another person's signing | `Signaryx.Blazor` shows whatever ids the page gives it, so the application must check them. It refuses a participant or document of another session or tenant. |
| A vendor key leaks | Keys come from the application, and are never stored. They are sent over HTTPS, or to the same machine, and never to a redirected address. |

## What the application must do

- **Confirm who the person is** before each call. Signaryx records the signer or approver it is given.
- **Decide who may approve.** Signaryx checks that an approver owns the saved signature, not their role. An approval
  that is sent on with `ApprovedSignings` asks other people to sign at once.
- **Take the tenant from the signed-in user**, never from the request.
- **Check access before showing a `Signaryx.Blazor` component.** Its ids decide for whom it acts. An id in the address of a
  page proves nothing.
- **Compare `TenantId`** after `RetrieveDocumentByIdAsync`, which returns a document of any tenant. Pass only a
  document retrieved this way to `RetrieveDocumentContentAsync`.
- **Decide who may send a document.** `SigningInvitations` asks people to sign at once, and records `SentBy` as given.
- **Create new ids itself**, and don't accept them from a user. A document that already has the id of a session keeps
  that session's signed document from being stored.
- **Limit the size of uploads.** Signaryx sets no limit on PDFs, and opens them in memory.
- **Scan uploads for malware** if people will open them. Signaryx does not.
- **Escape names and texts** before putting them in an email or a web page. Signaryx stores them as they were typed.
- **Limit requests** for each user and address, above all to the code and signing pages.
- **Send signer tokens only to the signer**, let them expire soon, and keep them out of logs. Put them after `#` in a
  link.
- **Protect the Data Protection keys** of an application that uses `Signaryx.AspNetCore`. Whoever has them can make a
  token for any signer.
- **Keep the Azure container private**, and sign in to it with an identity rather than an account key where possible.
- **Protect the database, the files, the backups and the logs.** Signaryx does not encrypt them itself. Error logs can
  hold ids and database messages.
- **Keep the certificate key in a vault**, for example through `PdfSealOptions.Key`.
- **Renew seals before `RenewBeforeDate`**, if signed PDFs must be provable for years.

## Known risks

- Someone who can write to the database can rebuild a whole audit trail, or remove its latest events, without being
  detected. The trail is not signed with a key. Sealing the signed PDF protects the document, but not the trail.
- Signature images are not part of the audit trail.
- A stolen one-time code hash can be guessed quickly, because a code has only six digits. Its ten minutes of life
  are the protection.
- Whoever has a signer's link can read the document and, unless a one-time code is required, sign. A token can't be
  withdrawn before it expires, except by cancelling the session.
- A one-time code proves access to a mailbox or a phone, not the identity of a person.
- For a signing vendor, the dates in the audit trail say when Signaryx learned of a signature. The vendor's own audit
  trail is not stored.
- A download from the signing vendor has no size limit.
- After `RenewBeforeDate` the check can still report an archived seal as valid, because the library accepts the last
  timestamp even when its certificate has expired. Other PDF readers can be stricter, so go by the date.
- The default PDF engine relies on PDFsharp and SimpleSign to read untrusted PDFs. SimpleSign is new, so follow its updates.
- `Signaryx.Avalonia` and `Signaryx.Maui` draw the PDF on the signer's device with PDFium, which is native code. Update
  them when PDFium gets security fixes.
- `Signaryx.Blazor` draws PDFs with PDFium in the process of the web application, also those that a user has just uploaded.
  A security hole in PDFium would therefore reach the server. Update it quickly, and show `AgreementComponent` only to
  people you know.
- The address of a signing vendor's page lets whoever has it sign. The app packages and
  `Signaryx.Blazor` can open it in the browser, which may keep it in its history.
- Never tried: webhooks from a real DocuSeal account, a public timestamp server, and a certificate from a public issuer.

Signaryx does not decide whether a signature is legally valid. That depends on the country and the kind of document.

## Reporting a problem

Please don't put the details of a security problem in a public issue. Open an issue that only asks for a private way
to get in touch.
