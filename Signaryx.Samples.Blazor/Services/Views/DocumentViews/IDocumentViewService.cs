// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Samples.Blazor.Models.Documents;

namespace Signaryx.Samples.Blazor.Services.Views.DocumentViews
{
    public interface IDocumentViewService
    {
        /// <summary>Stores a new copy of the document and returns its Id.</summary>
        ValueTask<Guid> AddSampleDocumentAsync(
            SampleDocument sampleDocument,
            CancellationToken cancellationToken = default);
    }
}
