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

        public ValueTask<string> SaveFileAsync(
            string filePath,
            Stream content,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
