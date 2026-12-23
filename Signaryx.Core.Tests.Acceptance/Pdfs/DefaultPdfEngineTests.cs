// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Tests.Acceptance.Brokers;
using Signaryx.Pdf;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public class DefaultPdfEngineTests : PdfEngineTests
    {
        public DefaultPdfEngineTests(CertificateAuthorityBroker certificateAuthorityBroker)
            : base(certificateAuthorityBroker)
        { }

        protected override IPdfEngine CreatePdfEngine(
            PdfSealOptions sealOptions = null,
            PdfCheckOptions checkOptions = null) =>
            new PdfEngine(sealOptions, checkOptions);
    }
}
