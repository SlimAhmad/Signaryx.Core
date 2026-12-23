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
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Services.Foundations.Pdfs;
using Signaryx.Core.Services.Foundations.SignatureFields;

namespace Signaryx.Core.Services.Orchestrations.SignatureFields
{
    internal partial class SignatureFieldOrchestrationService : ISignatureFieldOrchestrationService
    {
        private readonly ISignatureFieldService signatureFieldService;
        private readonly IPdfService pdfService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SignatureFieldOrchestrationService(
            ISignatureFieldService signatureFieldService,
            IPdfService pdfService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signatureFieldService = signatureFieldService;
            this.pdfService = pdfService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Stream> StampSignatureFieldsAsync(
            Stream content,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateContentIsNotNull(content);
            ValidateSignatureFieldsAreNotNull(signatureFields);
            ValidateSignatureFieldsAreNotEmpty(signatureFields);

            Stream stampedContent = content;

            foreach (SignatureField signatureField in signatureFields)
            {
                stampedContent =
                    await StampSignatureFieldAsync(
                        content, stampedContent, signatureField, cancellationToken);
            }

            return stampedContent;
        }, cancellationToken);

        // Each stamp makes a new PDF. The ones in between are closed here, and the caller closes its own.
        private async ValueTask<Stream> StampSignatureFieldAsync(
            Stream content,
            Stream stampedContent,
            SignatureField signatureField,
            CancellationToken cancellationToken)
        {
            try
            {
                return await this.pdfService.StampPdfAsync(
                    stampedContent, CreateStamp(signatureField), cancellationToken);
            }
            finally
            {
                if (stampedContent != content)
                {
                    await stampedContent.DisposeAsync();
                }
            }
        }

        private static PdfStamp CreateStamp(SignatureField signatureField)
        {
            return new PdfStamp
            {
                Image = signatureField.Image,
                PageNumber = signatureField.PageNumber,
                Left = signatureField.Left,
                Top = signatureField.Top,
                Width = signatureField.Width,
                Height = signatureField.Height
            };
        }

        public ValueTask<List<SignatureField>> EnsureSignatureFieldsAsync(
            Guid signingSessionId,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSignatureFieldsAreNotNull(signatureFields);

            List<SignatureField> existingSignatureFields =
                await this.signatureFieldService.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    signingSessionId, cancellationToken);

            ValidateExistingSignatureFields(signatureFields, existingSignatureFields);

            IEnumerable<SignatureField> missingSignatureFields =
                signatureFields.ExceptBy(
                    existingSignatureFields.Select(existingSignatureField => existingSignatureField.Id),
                    signatureField => signatureField.Id);

            foreach (SignatureField signatureField in missingSignatureFields)
            {
                await this.signatureFieldService.AddSignatureFieldAsync(
                    signatureField, cancellationToken);
            }

            return signatureFields;
        }, cancellationToken);

        public ValueTask<List<SignatureField>> RetrieveSignatureFieldsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            List<SignatureField> signatureFields =
                await this.signatureFieldService.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    signingSessionId, cancellationToken);

            ValidateTenant(tenantId, signatureFields);

            return signatureFields;
        }, cancellationToken);

        public ValueTask<List<SignatureField>> SignSignatureFieldsAsync(
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSignatureFieldsAreNotNull(signatureFields);

            DateTimeOffset signedDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            var signedSignatureFields = new List<SignatureField>();

            foreach (SignatureField signatureField in signatureFields)
            {
                signatureField.SignedDate = signedDate;

                signedSignatureFields.Add(
                    await this.signatureFieldService.ModifySignatureFieldAsync(
                        signatureField, cancellationToken));
            }

            return signedSignatureFields;
        }, cancellationToken);

        public ValueTask<bool> CanSealPdfsAsync(
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.pdfService.CanSealPdfsAsync(cancellationToken);
        }, cancellationToken);

        public ValueTask<Stream> SealPdfAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.pdfService.SealPdfAsync(content, cancellationToken);
        }, cancellationToken);

        public ValueTask<Stream> RenewPdfSealAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.pdfService.RenewPdfSealAsync(content, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<PdfSignature>> CheckPdfSignaturesAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.pdfService.CheckPdfSignaturesAsync(content, cancellationToken);
        }, cancellationToken);
    }
}
