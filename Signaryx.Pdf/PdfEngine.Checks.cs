// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;

namespace Signaryx.Pdf
{
    public partial class PdfEngine
    {
        public ValueTask<List<PdfSignature>> CheckPdfSignaturesAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
