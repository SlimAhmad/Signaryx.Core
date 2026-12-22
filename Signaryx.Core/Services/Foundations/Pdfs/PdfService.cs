// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
            throw new NotImplementedException();
    }
}
