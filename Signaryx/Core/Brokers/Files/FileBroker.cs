// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Files;

namespace Signaryx.Core.Brokers.Files
{
    internal class FileBroker : IFileBroker
    {
        private readonly IFileStorageProvider fileStorageProvider;

        public FileBroker(IFileStorageProvider fileStorageProvider) =>
            this.fileStorageProvider = fileStorageProvider;

        public async ValueTask<string> WriteFileAsync(
            string filePath,
            Stream content,
            CancellationToken cancellationToken = default) =>
            await this.fileStorageProvider.SaveFileAsync(filePath, content, cancellationToken);

        public async ValueTask<Stream> ReadFileAsync(
            string fileReference,
            CancellationToken cancellationToken = default) =>
            await this.fileStorageProvider.OpenFileAsync(fileReference, cancellationToken);
    }
}
