// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Avalonia.Brokers.Pdfs
{
    internal interface IPdfBroker
    {
        ValueTask<List<byte[]>> RenderPagesAsync(
            byte[] pdf,
            int width,
            CancellationToken cancellationToken = default);
    }
}
