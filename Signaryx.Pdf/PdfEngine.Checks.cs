// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PdfSharp.Pdf;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.Pdfs.Exceptions.Engines;
using SimpleSign.Core.Policies;
using SimpleSign.Core.Validation;
using SimpleSign.PAdES.Inspection;
using SimpleSign.PAdES.Validation;

namespace Signaryx.Pdf
{
    public partial class PdfEngine
    {
        private static readonly ValidationPolicy strictPolicy = CreateStrictPolicy();

        public ValueTask<List<PdfSignature>> CheckPdfSignaturesAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            byte[] pdf = await ReadPdfAsync(content, cancellationToken);

            return await FindPdfSignaturesAsync(pdf, cancellationToken);
        });

        private async ValueTask<List<PdfSignature>> FindPdfSignaturesAsync(
            byte[] pdf,
            CancellationToken cancellationToken)
        {
            PdfInspectionResult inspection = await InspectPdfAsync(pdf, cancellationToken);
            ValidateIsNotEncrypted(inspection);

            var validator = new PdfSignatureValidator(
                this.httpClientProvider,
                new ValidationOptions
                {
                    Policy = strictPolicy,
                    CheckRevocation = this.checkOptions.ChecksRevocation,
                    TrustSystemRoots = true
                },
                logger: null,
                [new PdfTrustAnchorProvider(this.checkOptions.TrustedRoots)],
                chainValidationProviders: null);

            IReadOnlyList<SignatureValidationResult> results =
                await validator.ValidateAsync(new MemoryStream(pdf), cancellationToken: cancellationToken);

            // Names can repeat, because timestamps are named after the second they were made in. Both lists have the
            // same order, but only the results also hold fields that nobody signed.
            Dictionary<SignatureValidationResult, SignatureFieldInfo> signatures =
                results.Where(result => inspection.Signatures.Any(signature => signature.FieldName == result.FieldName))
                    .Zip(inspection.Signatures)
                        .ToDictionary(pair => pair.First, pair => pair.Second);

            bool hasEvidence = inspection.Document.SecurityStore is { IsPresent: true };

            return results.Where(result => result.IsDocumentTimestamp is false)
                .Select(result => CreatePdfSignature(
                    result,
                    renewBeforeDate: FindRenewBeforeDate(result, signatures, hasEvidence)))
                        .ToList();
        }

        // By default the library only warns when a PDF was changed in a way that its signature forbids.
        private static ValidationPolicy CreateStrictPolicy()
        {
            string[] changeConstraints =
                ["DocMDP", "FieldMDP", "SigFieldLock", "UndefinedChanges", "PdfAnnotationOverlap"];

            return changeConstraints.Aggregate(ValidationPolicy.Default, (policy, constraint) =>
                policy.With(
                    $"SignatureConstraints/BasicSignatureConstraints/{constraint}",
                    new PolicyConstraint(ConstraintLevel.Fail)));
        }

        private static async ValueTask<PdfInspectionResult> InspectPdfAsync(
            byte[] pdf,
            CancellationToken cancellationToken)
        {
            PdfInspectionResult inspection = await FindSignaturesAsync(pdf, cancellationToken);

            // The signing library finds no signatures in a PDF that is cut short, instead of refusing it.
            if (inspection.HasSignatures is false)
            {
                using PdfDocument document = OpenPdf(new MemoryStream(pdf));
            }

            return inspection;
        }

        private static async ValueTask<PdfInspectionResult> FindSignaturesAsync(
            byte[] pdf,
            CancellationToken cancellationToken)
        {
            try
            {
                return await PdfSignatureInspector.InspectAsync(
                    new MemoryStream(pdf), cancellationToken: cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                throw new InvalidPdfException(
                    message: "PDF could not be opened. It may be damaged or password protected.",
                    innerException: exception,
                    data: exception.Data);
            }
        }

        private static async ValueTask<byte[]> ReadPdfAsync(Stream content, CancellationToken cancellationToken)
        {
            using var pdf = new MemoryStream();
            await content.CopyToAsync(pdf, cancellationToken);

            return pdf.ToArray();
        }

        // The evidence lasts as long as the certificate of the newest timestamp that covers it. Without
        // evidence inside the PDF, the signer's own certificate has to be valid too.
        private static DateTimeOffset? FindRenewBeforeDate(
            SignatureValidationResult result,
            Dictionary<SignatureValidationResult, SignatureFieldInfo> signatures,
            bool hasEvidence)
        {
            if (result.Indication is not SignatureIndication.Valid)
            {
                return null;
            }

            SignatureFieldInfo signature = signatures[result];

            SignatureValidationResult archiveTimestamp = signatures.Keys
                .Where(IsTrustedDocumentTimestamp)
                    .Where(other => GetSignedLength(signatures[other]) > GetSignedLength(signature))
                        .MaxBy(other => GetSignedLength(signatures[other]));

            DateTimeOffset certificateExpiryDate = result.SignerCertificate.NotAfter;

            DateTimeOffset? timestampExpiryDate =
                archiveTimestamp?.SignerCertificate.NotAfter ?? signature.Timestamp?.TsaCertificate?.NotAfter;

            return timestampExpiryDate is null
                || (hasEvidence is false && certificateExpiryDate < timestampExpiryDate)
                    ? certificateExpiryDate
                    : timestampExpiryDate;
        }

        // The newest timestamp has no revocation evidence in the PDF until the next renewal, so its status can be
        // unconfirmed. The library relies on such a timestamp too, as long as it is intact and trusted.
        private static bool IsTrustedDocumentTimestamp(SignatureValidationResult result)
        {
            return result.IsDocumentTimestamp
                && result.IsIntegrityValid
                && result.IsSignatureValid
                && result.IsCertificateChainValid
                && result.Indication is not SignatureIndication.Invalid;
        }

        // A later signature or timestamp covers more of the file than an earlier one.
        private static long GetSignedLength(SignatureFieldInfo signature) =>
            signature.ByteRange.Offset2 + signature.ByteRange.Length2;

        private static PdfSignature CreatePdfSignature(
            SignatureValidationResult result,
            DateTimeOffset? renewBeforeDate)
        {
            return new PdfSignature
            {
                FieldName = result.FieldName,
                SignerName = result.SignerName,

                Status = result.Indication switch
                {
                    SignatureIndication.Valid => PdfSignatureStatus.Valid,
                    SignatureIndication.Invalid => PdfSignatureStatus.Invalid,
                    _ => PdfSignatureStatus.Unconfirmed
                },

                StatusReason = result.SubIndication?.ToString(),
                SignedDate = result.SigningTime,
                HasTrustedTimestamp = result.HasValidTimestamp is true && result.IsTsaTrusted is true,
                RenewBeforeDate = renewBeforeDate
            };
        }
    }
}
