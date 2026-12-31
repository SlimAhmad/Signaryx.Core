// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
            string fullPath = GetFullPath(filePath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            string temporaryPath = $"{fullPath}.{Guid.NewGuid():N}.tmp";

            try
            {
                await using (var fileStream = new FileStream(temporaryPath, FileMode.CreateNew))
                {
                    await content.CopyToAsync(fileStream, cancellationToken);
                }

                File.Move(sourceFileName: temporaryPath, destFileName: fullPath, overwrite: true);
            }
            finally
            {
                File.Delete(temporaryPath);
            }

            return filePath;
        }

        public async ValueTask<Stream> OpenFileAsync(
            string fileReference,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return new FileStream(
                GetFullPath(fileReference),
                new FileStreamOptions { Options = FileOptions.Asynchronous });
        }

        private string GetFullPath(string filePath)
        {
            string fullPath = Path.GetFullPath(Path.Combine(this.rootPath, filePath));
            string rootFolder = Path.TrimEndingDirectorySeparator(this.rootPath) + Path.DirectorySeparatorChar;

            if (fullPath.StartsWith(rootFolder, StringComparison.Ordinal) is false)
            {
                throw new UnauthorizedAccessException(
                    message: "The file path is outside the storage folder.");
            }

            return fullPath;
        }
    }
}
