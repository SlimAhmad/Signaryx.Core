// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Signaryx.Abstractions.Files;

namespace Signaryx.AzureBlobs
{
    public sealed class AzureBlobStorageProvider : IFileStorageProvider
    {
        private readonly BlobContainerClient blobContainerClient;

        /// <summary>
        /// Keeps files in one container. The client brings the address and the sign-in, and the
        /// container must exist.
        /// </summary>
        public AzureBlobStorageProvider(BlobContainerClient blobContainerClient) =>
            this.blobContainerClient = blobContainerClient;

        public async ValueTask<string> SaveFileAsync(
            string filePath,
            Stream content,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public async ValueTask<Stream> OpenFileAsync(
            string fileReference,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
