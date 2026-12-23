// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages;

namespace Signaryx.Avalonia.Services.Foundations.DocumentPages
{
    internal interface IDocumentPageService
    {
        ValueTask<List<DocumentPage>> RetrieveDocumentPagesAsync(
            byte[] document,
            CancellationToken cancellationToken = default);
    }
}
