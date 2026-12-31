// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Azure.Storage.Blobs;
using Signaryx.AzureBlobs;

namespace Signaryx
{
    public static class AzureBlobsSignaryxBuilderExtensions
    {
        /// <summary>Keeps the document files in this container, which must exist and be private.</summary>
        public static SignaryxBuilder UseAzureBlobs(
            this SignaryxBuilder builder,
            BlobContainerClient blobContainerClient)
        {
            ArgumentNullException.ThrowIfNull(blobContainerClient);

            return builder.UseFileStorage(new AzureBlobStorageProvider(blobContainerClient));
        }
    }
}
