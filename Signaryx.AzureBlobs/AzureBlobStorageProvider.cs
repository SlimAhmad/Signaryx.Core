// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Identity;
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
            CancellationToken cancellationToken = default)
        {
            ValidateFilePath(filePath);

            // Azure shows a file only once all of its content has arrived.
            await TranslateExceptionsAsync(async () =>
                await this.blobContainerClient.GetBlobClient(filePath)
                    .UploadAsync(content, overwrite: true, cancellationToken));

            return filePath;
        }

        public async ValueTask<Stream> OpenFileAsync(
            string fileReference,
            CancellationToken cancellationToken = default)
        {
            ValidateFilePath(fileReference);
            var content = new MemoryStream();

            // Reading the whole file here lets a lost connection fail here too, and not later in the caller.
            await TranslateExceptionsAsync(async () =>
                await this.blobContainerClient.GetBlobClient(fileReference)
                    .DownloadToAsync(content, cancellationToken));

            content.Position = 0;

            return content;
        }

        // An address resolves "." and "..", so such a path could reach another container.
        private static void ValidateFilePath(string filePath)
        {
            if (filePath.Contains('\\') || filePath.Split('/').Any(name => name is "" or "." or ".."))
            {
                throw new UnauthorizedAccessException(
                    message: "The file path is outside the storage container.");
            }
        }

        private static async ValueTask TranslateExceptionsAsync(Func<ValueTask> function)
        {
            try
            {
                await function();
            }
            catch (RequestFailedException requestFailedException)
                when (requestFailedException.Status is 401 or 403)
            {
                throw new UnauthorizedAccessException(
                    message: "Azure Blob Storage refused access.",
                    inner: requestFailedException);
            }
            catch (AuthenticationFailedException authenticationFailedException)
            {
                throw new UnauthorizedAccessException(
                    message: "The sign-in to Azure failed.",
                    inner: authenticationFailedException);
            }
            catch (RequestFailedException requestFailedException)
            {
                throw new IOException(
                    message: "Azure Blob Storage failed or could not be reached.",
                    innerException: requestFailedException);
            }
            catch (AggregateException aggregateException)
            {
                // Holds the failure of each attempt.
                throw new IOException(
                    message: "Azure Blob Storage failed or could not be reached.",
                    innerException: aggregateException);
            }
        }
    }
}
