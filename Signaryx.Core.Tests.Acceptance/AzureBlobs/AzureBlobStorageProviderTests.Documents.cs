// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.AzureBlobs
{
    public partial class AzureBlobStorageProviderTests
    {
        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldAddDocumentAndRetrieveItsContentAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.CreateAzureBlobsClient(databaseName, this.blobContainerClient);

            var documentId = Guid.NewGuid();
            byte[] expectedContent = GetRandomContent();
            using var inputContent = new MemoryStream(buffer: expectedContent);

            var inputDocument = new Document
            {
                Id = documentId,
                TenantId = Guid.NewGuid(),
                OriginalDocumentId = documentId,
                Version = 1,
                Name = "Offer letter.pdf",
                ContentType = "application/pdf",
                CreatedDate = DateTimeOffset.UtcNow
            };

            // when
            Document storedDocument =
                await signaryxClient.Documents.AddDocumentAsync(
                    inputDocument, inputContent, cancellationToken);

            await using Stream actualContent =
                await signaryxClient.Documents.RetrieveDocumentContentAsync(
                    storedDocument, cancellationToken);

            // then
            (await GetSavedFilesAsync(cancellationToken))
                .Should().Equal(storedDocument.FileReference);

            using var copy = new MemoryStream();
            await actualContent.CopyToAsync(copy, cancellationToken);
            copy.ToArray().Should().Equal(expectedContent);
        }
    }
}
