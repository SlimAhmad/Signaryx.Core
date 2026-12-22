// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Core.Brokers.Files
{
    internal interface IFileBroker
    {
        ValueTask<string> WriteFileAsync(
            string filePath,
            Stream content,
            CancellationToken cancellationToken = default);

        ValueTask<Stream> ReadFileAsync(
            string fileReference,
            CancellationToken cancellationToken = default);
    }
}
