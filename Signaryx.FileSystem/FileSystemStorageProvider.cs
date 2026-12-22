// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Files;

namespace Signaryx.FileSystem
{
    public sealed class FileSystemStorageProvider : IFileStorageProvider
    {
        private readonly string rootPath;

        public FileSystemStorageProvider(string rootPath) =>
            this.rootPath = Path.GetFullPath(rootPath);

        public async ValueTask<string> SaveFileAsync(
            string filePath,
            Stream content,
            CancellationToken cancellationToken = default)
        {
            string fullPath = Path.GetFullPath(Path.Combine(this.rootPath, filePath));
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            await using (var fileStream = new FileStream(fullPath, FileMode.CreateNew))
            {
                await content.CopyToAsync(fileStream, cancellationToken);
            }

            return filePath;
        }
    }
}
