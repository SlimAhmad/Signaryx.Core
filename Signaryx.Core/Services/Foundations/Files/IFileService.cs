// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Core.Services.Foundations.Files
{
    internal interface IFileService
    {
        ValueTask<string> AddFileAsync(
            string filePath,
            Stream content,
            CancellationToken cancellationToken = default);

        ValueTask<Stream> RetrieveFileAsync(
            string fileReference,
            CancellationToken cancellationToken = default);
    }
}
