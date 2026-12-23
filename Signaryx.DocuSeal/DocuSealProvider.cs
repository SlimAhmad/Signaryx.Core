// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.DocuSeal.Models.Exceptions;
using Signaryx.DocuSeal.Models.Submissions;

namespace Signaryx.DocuSeal
{
    public partial class DocuSealProvider : ISigningProvider
    {
        private const string CompletedStatus = "completed";
        private static readonly TimeSpan sendingLimit = TimeSpan.FromSeconds(90);
        private readonly Func<Guid, CancellationToken, ValueTask<DocuSealAccount>> retrieveAccountAsync;

        /// <summary>Uses one DocuSeal account for every tenant.</summary>
        /// <exception cref="InvalidDocuSealAccountException">
        /// The API key is missing or the address is not a secure one.
        /// </exception>
        public DocuSealProvider(DocuSealAccount docuSealAccount)
        {
            ValidateAccount(docuSealAccount);
            this.retrieveAccountAsync = (_, _) => ValueTask.FromResult(docuSealAccount);
        }

        /// <summary>Asks your app for the DocuSeal account of a tenant each time it needs one.</summary>
        public DocuSealProvider(Func<Guid, CancellationToken, ValueTask<DocuSealAccount>> retrieveAccountAsync)
        {
            ArgumentNullException.ThrowIfNull(retrieveAccountAsync);
            this.retrieveAccountAsync = retrieveAccountAsync;
        }

        public string Name => "DocuSeal";

        public ValueTask<string> SendSigningRequestAsync(
            SigningRequest signingRequest,
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningRequest(signingRequest, content);
            byte[] file = await ReadFileAsync(content, cancellationToken);
            ValidateFileIsPdf(file);
            using var limitedSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            limitedSource.CancelAfter(sendingLimit);
            DocuSealAccount account = await RetrieveAccountAsync(signingRequest.TenantId, limitedSource.Token);
            long? existingSubmissionId = await FindSubmissionIdAsync(account, signingRequest, limitedSource.Token);

            if (existingSubmissionId is not null)
            {
                return FormatReference(existingSubmissionId.Value);
            }

            Submission submission = await SendAsync<Submission>(
                account,
                HttpMethod.Post,
                relativeUrl: "submissions/pdf",
                body: CreateSubmissionBody(signingRequest, file),
                limitedSource.Token);

            return FormatReference(submission.Id);
        });

        public ValueTask<SigningReport> RetrieveSigningReportAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateReference(reference);
            DocuSealAccount account = await RetrieveAccountAsync(tenantId, cancellationToken);
            Submission submission = await RetrieveSubmissionAsync(account, reference, cancellationToken);

            return new SigningReport
            {
                Status = MapStatus(submission),
                Signers = submission.Submitters.SelectMany(MapSigner).ToList()
            };
        });

        public ValueTask CancelSigningRequestAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateReference(reference);
            DocuSealAccount account = await RetrieveAccountAsync(tenantId, cancellationToken);
            Submission submission = await RetrieveSubmissionAsync(account, reference, cancellationToken);
            ValidateSubmissionIsNotCompleted(submission);

            if (submission.ArchivedAt is not null)
            {
                return;
            }

            await SendAsync<Submission>(
                account,
                HttpMethod.Delete,
                relativeUrl: $"submissions/{reference}",
                body: null,
                cancellationToken);
        });

        public ValueTask<Stream> RetrieveSignedDocumentAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateReference(reference);
            DocuSealAccount account = await RetrieveAccountAsync(tenantId, cancellationToken);
            Submission submission = await RetrieveSubmissionAsync(account, reference, cancellationToken);
            ValidateSubmissionIsCompleted(submission);

            SubmissionDocuments submissionDocuments = await SendAsync<SubmissionDocuments>(
                account,
                HttpMethod.Get,
                relativeUrl: $"submissions/{reference}/documents",
                body: null,
                cancellationToken);

            ValidateDocuments(submissionDocuments, account);
            return await DownloadAsync(submissionDocuments.Documents.Single().Url, cancellationToken);
        });

        public ValueTask<Guid?> ReadSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateWebhookIsNotNull(signingWebhook);
            DocuSealAccount account = await RetrieveAccountAsync(tenantId, cancellationToken);
            ValidateWebhookSecret(account);
            ValidateWebhookSignature(signingWebhook, account.WebhookSecret);

            return ReadSigningSessionId(signingWebhook.Body);
        });

        private async ValueTask<DocuSealAccount> RetrieveAccountAsync(
            Guid tenantId,
            CancellationToken cancellationToken)
        {
            DocuSealAccount account = await this.retrieveAccountAsync(tenantId, cancellationToken);
            ValidateAccount(account);

            return account;
        }

        private static async ValueTask<long?> FindSubmissionIdAsync(
            DocuSealAccount account,
            SigningRequest signingRequest,
            CancellationToken cancellationToken)
        {
            string externalId = FormatExternalId(
                signingRequest.SigningSessionId,
                signingRequest.Signers.First().ParticipantId);

            SubmitterPage submitterPage = await SendAsync<SubmitterPage>(
                account,
                HttpMethod.Get,
                relativeUrl: $"submitters?external_id={Uri.EscapeDataString(externalId)}",
                body: null,
                cancellationToken);

            return submitterPage.Data
                .Find(submitter => submitter.ExternalId == externalId)?
                .SubmissionId;
        }

        private static async ValueTask<byte[]> ReadFileAsync(Stream content, CancellationToken cancellationToken)
        {
            using var file = new MemoryStream();
            await content.CopyToAsync(file, cancellationToken);

            return file.ToArray();
        }

        private static object CreateSubmissionBody(SigningRequest signingRequest, byte[] file)
        {
            List<int> signingOrders = signingRequest.Signers
                .Select(signer => signer.SigningOrder)
                .Distinct()
                .Order()
                .ToList();

            return new
            {
                Name = signingRequest.DocumentName,
                Order = "preserved",
                RemoveTags = false,
                ExpireAt = FormatDate(signingRequest.ExpirationDate),
                Documents = new[]
                {
                    new
                    {
                        Name = signingRequest.DocumentName,
                        File = Convert.ToBase64String(file),
                        Fields = signingRequest.Signers.SelectMany(CreateFields)
                    }
                },
                Submitters = signingRequest.Signers.Select((signer, index) => new
                {
                    Role = FormatRole(index),
                    signer.Name,
                    signer.Email,
                    ExternalId = FormatExternalId(signingRequest.SigningSessionId, signer.ParticipantId),
                    Order = signingOrders.IndexOf(signer.SigningOrder)
                })
            };
        }

        private static IEnumerable<object> CreateFields(SigningRequestSigner signer, int index)
        {
            return signer.Fields.Select((field, fieldIndex) => new
            {
                Name = $"{FormatRole(index)} signature {fieldIndex + 1}",
                Type = "signature",
                Role = FormatRole(index),
                Required = true,
                Areas = new[]
                {
                    new
                    {
                        X = field.Left,
                        Y = field.Top,
                        W = field.Width,
                        H = field.Height,
                        Page = field.PageNumber
                    }
                }
            });
        }

        private static string FormatRole(int index) =>
            $"Signer {index + 1}";

        private static string FormatExternalId(Guid signingSessionId, Guid participantId) =>
            $"signaryx:{signingSessionId}:{participantId}";

        private static string FormatReference(long submissionId) =>
            submissionId.ToString(CultureInfo.InvariantCulture);

        private static string FormatDate(DateTimeOffset? date) =>
            date?.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss 'UTC'", CultureInfo.InvariantCulture);

        private static ValueTask<Submission> RetrieveSubmissionAsync(
            DocuSealAccount account,
            string reference,
            CancellationToken cancellationToken)
        {
            return SendAsync<Submission>(
                account,
                HttpMethod.Get,
                relativeUrl: $"submissions/{reference}",
                body: null,
                cancellationToken);
        }

        private static SigningReportStatus MapStatus(Submission submission)
        {
            return submission.Status switch
            {
                CompletedStatus => SigningReportStatus.Completed,
                "declined" => SigningReportStatus.Declined,
                _ when submission.ArchivedAt is not null => SigningReportStatus.Cancelled,
                "expired" => SigningReportStatus.Expired,
                "pending" => SigningReportStatus.InProgress,
                _ => throw new FailedDocuSealException(message: "DocuSeal returned an unknown status.")
            };
        }

        private static IEnumerable<SignerReport> MapSigner(Submitter submitter)
        {
            if (TryReadExternalId(submitter.ExternalId, out _, out Guid participantId))
            {
                yield return new SignerReport
                {
                    ParticipantId = participantId,
                    SignedDate = submitter.CompletedAt,
                    DeclinedDate = submitter.DeclinedAt
                };
            }
        }

        private static bool TryReadExternalId(
            string externalId,
            out Guid signingSessionId,
            out Guid participantId)
        {
            signingSessionId = Guid.Empty;
            participantId = Guid.Empty;
            string[] parts = externalId?.Split(':') ?? [];

            return parts.Length == 3
                && parts[0] == "signaryx"
                && Guid.TryParse(parts[1], out signingSessionId)
                && Guid.TryParse(parts[2], out participantId);
        }

        public ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            string reference,
            Guid participantId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateReference(reference);
            DocuSealAccount account = await RetrieveAccountAsync(tenantId, cancellationToken);
            Submission submission = await RetrieveSubmissionAsync(account, reference, cancellationToken);

            Submitter submitter = submission.Submitters.Find(submitter =>
                TryReadExternalId(submitter.ExternalId, out _, out Guid submitterId)
                    && submitterId == participantId);

            ValidateSubmitter(submitter);

            return CreateSigningPage(account, submitter.Slug);
        });

        internal static Uri CreateSigningPage(DocuSealAccount account, string slug)
        {
            string signingAddress = account.SigningAddress ?? FindSigningAddress(account.ApiAddress);

            return new Uri($"{signingAddress.TrimEnd('/')}/s/{slug}");
        }

        // DocuSeal's own service has the API on a host of its own. Other servers have it in the folder api.
        private static string FindSigningAddress(string apiAddress)
        {
            string address = apiAddress.TrimEnd('/');

            return address switch
            {
                "https://api.docuseal.com" => "https://docuseal.com",
                "https://api.docuseal.eu" => "https://docuseal.eu",
                _ when address.EndsWith("/api") => address[..^"/api".Length],
                _ => address
            };
        }
    }
}
