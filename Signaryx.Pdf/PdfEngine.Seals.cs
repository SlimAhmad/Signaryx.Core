// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Pdf
{
    public partial class PdfEngine
    {
        public async ValueTask<bool> CanSealPdfsAsync(CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Stream> SealPdfAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
