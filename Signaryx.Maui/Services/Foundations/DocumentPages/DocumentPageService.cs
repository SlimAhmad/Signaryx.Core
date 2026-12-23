// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Maui.Brokers.Loggings;
using Signaryx.Maui.Brokers.Pdfs;
using Signaryx.Maui.Models.Services.Foundations.DocumentPages;

namespace Signaryx.Maui.Services.Foundations.DocumentPages
{
    internal partial class DocumentPageService : IDocumentPageService
    {
        // Sharp enough for a phone or a large window, and small enough to keep many pages in memory.
        private const int PageWidth = 1200;
        private readonly IPdfBroker pdfBroker;
        private readonly ILoggingBroker loggingBroker;

        public DocumentPageService(
            IPdfBroker pdfBroker,
            ILoggingBroker loggingBroker)
        {
            this.pdfBroker = pdfBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<DocumentPage>> RetrieveDocumentPagesAsync(
            byte[] document,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateDocument(document);

            List<byte[]> images =
                await this.pdfBroker.RenderPagesAsync(document, PageWidth, cancellationToken);

            return images.Select((image, index) => new DocumentPage { Number = index + 1, Image = image }).ToList();
        }, cancellationToken);
    }
}
