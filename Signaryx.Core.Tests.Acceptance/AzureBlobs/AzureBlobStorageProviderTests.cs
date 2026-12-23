// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Core;
using Azure.Identity;
using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Signaryx.Abstractions.Files;
using Signaryx.AzureBlobs;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.AzureBlobs
{
    [Collection(nameof(ClientTestCollection))]
    public partial class AzureBlobStorageProviderTests : IAsyncLifetime
    {
        private readonly ClientBroker clientBroker;
        private readonly BlobContainerClient blobContainerClient;
        private readonly IFileStorageProvider fileStorageProvider;

        public AzureBlobStorageProviderTests(ClientBroker clientBroker)
        {
            this.clientBroker = clientBroker;

            this.blobContainerClient =
                new BlobContainerClient(
                    connectionString: clientBroker.AzureBlobsConnectionString,
                    blobContainerName: Guid.NewGuid().ToString());

            this.fileStorageProvider = new AzureBlobStorageProvider(this.blobContainerClient);
        }

        public async ValueTask InitializeAsync() =>
            await this.blobContainerClient.CreateAsync();

        public async ValueTask DisposeAsync() =>
            await this.blobContainerClient.DeleteIfExistsAsync();

        private static string GetRandomFilePath() =>
            $"{Guid.NewGuid()}/{Guid.NewGuid()}";

        private static byte[] GetRandomContent(int size = 100) =>
            RandomNumberGenerator.GetBytes(size);

        private async ValueTask<List<string>> GetSavedFilesAsync(CancellationToken cancellationToken)
        {
            var savedFiles = new List<string>();

            await foreach (BlobItem blobItem in this.blobContainerClient.GetBlobsAsync(
                cancellationToken: cancellationToken))
            {
                savedFiles.Add(blobItem.Name);
            }

            return savedFiles;
        }

        private async ValueTask<byte[]> ReadSavedFileAsync(
            string filePath,
            CancellationToken cancellationToken)
        {
            Response<BlobDownloadResult> response =
                await this.blobContainerClient.GetBlobClient(filePath)
                    .DownloadContentAsync(cancellationToken);

            return response.Value.Content.ToArray();
        }

        private AzureBlobStorageProvider CreateProviderWithWrongKey()
        {
            var wrongCredential = new StorageSharedKeyCredential(
                accountName: this.blobContainerClient.AccountName,
                accountKey: Convert.ToBase64String(GetRandomContent()));

            return new AzureBlobStorageProvider(
                new BlobContainerClient(this.blobContainerClient.Uri, wrongCredential));
        }

        private static AzureBlobStorageProvider CreateProviderWithFailingSignIn()
        {
            return new AzureBlobStorageProvider(
                new BlobContainerClient(
                    new Uri("https://127.0.0.1:1/account/container"), new FailingCredential()));
        }

        // Nothing listens on this port. Trying again makes Azure's client collect the failures.
        private static AzureBlobStorageProvider CreateUnreachableProvider(int maxRetries)
        {
            var blobClientOptions = new BlobClientOptions();
            blobClientOptions.Retry.MaxRetries = maxRetries;
            blobClientOptions.Retry.Delay = TimeSpan.FromMilliseconds(1);

            return new AzureBlobStorageProvider(
                new BlobContainerClient(
                    new Uri("http://127.0.0.1:1/account/container"), blobClientOptions));
        }

        // As Azure's sign-in does when no identity works.
        private sealed class FailingCredential : TokenCredential
        {
            public override AccessToken GetToken(
                TokenRequestContext requestContext,
                CancellationToken cancellationToken) =>
                throw new AuthenticationFailedException(message: "The sign-in failed.");

            public override ValueTask<AccessToken> GetTokenAsync(
                TokenRequestContext requestContext,
                CancellationToken cancellationToken) =>
                throw new AuthenticationFailedException(message: "The sign-in failed.");
        }
    }
}
