// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Files;
using Signaryx.FileSystem;

namespace Signaryx.Core.Tests.Acceptance.FileSystems
{
    public partial class FileSystemStorageProviderTests : IDisposable
    {
        private readonly string rootPath;
        private readonly IFileStorageProvider fileStorageProvider;

        public FileSystemStorageProviderTests()
        {
            this.rootPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            this.fileStorageProvider = new FileSystemStorageProvider(this.rootPath);
        }

        public void Dispose()
        {
            if (Directory.Exists(this.rootPath))
            {
                Directory.Delete(this.rootPath, recursive: true);
            }
        }

        private static string GetRandomFilePath() =>
            $"{Guid.NewGuid()}/{Guid.NewGuid()}";

        private static byte[] GetRandomContent() =>
            Encoding.UTF8.GetBytes(Guid.NewGuid().ToString());

        private string[] GetSavedFiles()
        {
            return Directory.Exists(this.rootPath)
                ? Directory.GetFiles(this.rootPath, "*", SearchOption.AllDirectories)
                : [];
        }
    }
}
