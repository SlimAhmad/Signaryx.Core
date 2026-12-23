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

            return results.Where(result => result.IsDocumentTimestamp is false)
                .Select(CreatePdfSignature)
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

        private static PdfSignature CreatePdfSignature(SignatureValidationResult result)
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
                HasTrustedTimestamp = result.HasValidTimestamp is true && result.IsTsaTrusted is true
            };
        }
    }
}
