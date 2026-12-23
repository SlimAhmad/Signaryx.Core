// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Clients.Documents;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Documents.Exceptions;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.Documents
{
    [Collection(nameof(ClientTestCollection))]
    public class DocumentTests
    {
        private readonly ClientBroker clientBroker;

        public DocumentTests(ClientBroker clientBroker) =>
            this.clientBroker = clientBroker;

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldAddDocumentAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            byte[] inputContent = Encoding.UTF8.GetBytes("Offer letter");
            string expectedHash = Convert.ToHexStringLower(SHA256.HashData(inputContent));
            Document inputDocument = CreateDocument();

            // when
            await this.clientBroker.GetClient(databaseName).Documents.AddDocumentAsync(
                inputDocument, new MemoryStream(inputContent), cancellationToken);

            Document storedDocument =
                await storageBroker.Documents.SingleAsync(
                    document => document.Id == inputDocument.Id, cancellationToken);

            byte[] storedContent =
                await File.ReadAllBytesAsync(
                    Path.Combine(this.clientBroker.RootFolder, storedDocument.FileReference), cancellationToken);

            // then
            storedDocument.Hash.Should().Be(expectedHash);
            storedDocument.Size.Should().Be(inputContent.Length);
            storedContent.Should().Equal(inputContent);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldThrowValidationExceptionOnAddIfDocumentExistsAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] someContent = Encoding.UTF8.GetBytes("Offer letter");
            Document existingDocument = CreateDocument();

            IDocumentsClient documentsClient =
                this.clientBroker.GetClient(databaseName).Documents;

            await documentsClient.AddDocumentAsync(
                existingDocument, new MemoryStream(someContent), cancellationToken);

            // when
            ValueTask<Document> addDocumentTask =
                documentsClient.AddDocumentAsync(
                    existingDocument, new MemoryStream(someContent), cancellationToken);

            DocumentClientValidationException actualException =
                await Assert.ThrowsAsync<DocumentClientValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType<AlreadyExistsDocumentException>();
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRetrieveDocumentContentUnlessChangedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] inputContent = Encoding.UTF8.GetBytes("Offer letter");

            IDocumentsClient documentsClient =
                this.clientBroker.GetClient(databaseName).Documents;

            Document addedDocument =
                await documentsClient.AddDocumentAsync(
                    CreateDocument(), new MemoryStream(inputContent), cancellationToken);

            // when
            Document retrievedDocument =
                await documentsClient.RetrieveDocumentByIdAsync(
                    addedDocument.Id, cancellationToken);

            using var actualContent = new MemoryStream();

            await using (Stream retrievedContent =
                await documentsClient.RetrieveDocumentContentAsync(
                    retrievedDocument, cancellationToken))
            {
                await retrievedContent.CopyToAsync(actualContent, cancellationToken);
            }

            await File.WriteAllTextAsync(
                Path.Combine(this.clientBroker.RootFolder, retrievedDocument.FileReference),
                "Changed",
                cancellationToken);

            ValueTask<Stream> retrieveChangedContentTask =
                documentsClient.RetrieveDocumentContentAsync(
                    retrievedDocument, cancellationToken);

            DocumentClientValidationException actualException =
                await Assert.ThrowsAsync<DocumentClientValidationException>(
                    retrieveChangedContentTask.AsTask);

            // then
            actualContent.ToArray().Should().Equal(inputContent);
            actualException.InnerException.Data.Contains(nameof(Document.Hash)).Should().BeTrue();
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldThrowValidationExceptionOnAddIfOriginalDocumentBelongsToAnotherTenantAsync(
            string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] someContent = Encoding.UTF8.GetBytes("Offer letter");
            Document existingDocument = CreateDocument();
            Document foreignDocument = CreateDocument();
            foreignDocument.OriginalDocumentId = existingDocument.Id;
            foreignDocument.Version = 2;

            IDocumentsClient documentsClient =
                this.clientBroker.GetClient(databaseName).Documents;

            await documentsClient.AddDocumentAsync(
                existingDocument, new MemoryStream(someContent), cancellationToken);

            // when
            ValueTask<Document> addDocumentTask =
                documentsClient.AddDocumentAsync(
                    foreignDocument, new MemoryStream(someContent), cancellationToken);

            DocumentClientValidationException actualException =
                await Assert.ThrowsAsync<DocumentClientValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualException.InnerException.Data.Contains(nameof(Document.OriginalDocumentId)).Should().BeTrue();
        }

        private static Document CreateDocument()
        {
            Guid documentId = Guid.NewGuid();

            return new Document
            {
                Id = documentId,
                TenantId = Guid.NewGuid(),
                OriginalDocumentId = documentId,
                Version = 1,
                Name = "Offer letter.pdf",
                ContentType = "application/pdf",
                CreatedDate = DateTimeOffset.UtcNow
            };
        }
    }
}
