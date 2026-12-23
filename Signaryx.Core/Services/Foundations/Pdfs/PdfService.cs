// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Pdfs;

namespace Signaryx.Core.Services.Foundations.Pdfs
{
    internal partial class PdfService : IPdfService
    {
        private readonly IPdfEngineBroker pdfEngineBroker;
        private readonly ILoggingBroker loggingBroker;

        public PdfService(
            IPdfEngineBroker pdfEngineBroker,
            ILoggingBroker loggingBroker)
        {
            this.pdfEngineBroker = pdfEngineBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Stream> StampPdfAsync(
            Stream content,
            PdfStamp stamp,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidatePdfOnStamp(content, stamp);

            return await this.pdfEngineBroker.StampPdfAsync(
                content, stamp, cancellationToken);
        }, cancellationToken);

        public ValueTask<bool> CanSealPdfsAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.pdfEngineBroker.CanSealPdfsAsync(cancellationToken);
        }, cancellationToken);

        public ValueTask<Stream> SealPdfAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateContent(content);

            return await this.pdfEngineBroker.SealPdfAsync(content, cancellationToken);
        }, cancellationToken);

        public ValueTask<Stream> RenewPdfSealAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateContent(content);

            return await this.pdfEngineBroker.RenewPdfSealAsync(content, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<PdfSignature>> CheckPdfSignaturesAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateContent(content);

            return await this.pdfEngineBroker.CheckPdfSignaturesAsync(content, cancellationToken);
        }, cancellationToken);
    }
}
