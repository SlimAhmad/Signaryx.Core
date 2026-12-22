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
using Microsoft.Extensions.Logging.Abstractions;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Files;
using Signaryx.Core.Brokers.Hashes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Signaryx.Core.Services.Foundations.Documents;
using Signaryx.Core.Services.Foundations.Files;
using Signaryx.Core.Services.Foundations.Hashes;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Tests.Acceptance.Brokers;
using Signaryx.FileSystem;

namespace Signaryx.Core.Tests.Acceptance.Documents
{
    [Collection(nameof(ClientTestCollection))]
    public class DocumentTests : IDisposable
    {
        private readonly ClientBroker clientBroker;
        private readonly string rootFolder;

        public DocumentTests(ClientBroker clientBroker)
        {
            this.clientBroker = clientBroker;
            this.rootFolder = Directory.CreateTempSubdirectory(prefix: "signaryx-").FullName;
        }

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
            await CreateDocumentOrchestrationService(storageBroker).AddDocumentAsync(
                inputDocument, new MemoryStream(inputContent), cancellationToken);

            Document storedDocument =
                await storageBroker.Documents.SingleAsync(
                    document => document.Id == inputDocument.Id, cancellationToken);

            byte[] storedContent =
                await File.ReadAllBytesAsync(
                    Path.Combine(this.rootFolder, storedDocument.FileReference), cancellationToken);

            // then
            storedDocument.Hash.Should().Be(expectedHash);
            storedDocument.Size.Should().Be(inputContent.Length);
            storedContent.Should().Equal(inputContent);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldThrowDependencyValidationExceptionOnAddIfDocumentExistsAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            byte[] someContent = Encoding.UTF8.GetBytes("Offer letter");
            Document existingDocument = CreateDocument();

            IDocumentOrchestrationService documentOrchestrationService =
                CreateDocumentOrchestrationService(storageBroker);

            await documentOrchestrationService.AddDocumentAsync(
                existingDocument, new MemoryStream(someContent), cancellationToken);

            // when
            ValueTask<Document> addDocumentTask =
                documentOrchestrationService.AddDocumentAsync(
                    existingDocument, new MemoryStream(someContent), cancellationToken);

            DocumentOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<DocumentOrchestrationDependencyValidationException>(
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

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            byte[] inputContent = Encoding.UTF8.GetBytes("Offer letter");

            IDocumentOrchestrationService documentOrchestrationService =
                CreateDocumentOrchestrationService(storageBroker);

            Document addedDocument =
                await documentOrchestrationService.AddDocumentAsync(
                    CreateDocument(), new MemoryStream(inputContent), cancellationToken);

            // when
            Document retrievedDocument =
                await documentOrchestrationService.RetrieveDocumentByIdAsync(
                    addedDocument.Id, cancellationToken);

            using var actualContent = new MemoryStream();

            await using (Stream retrievedContent =
                await documentOrchestrationService.RetrieveDocumentContentAsync(
                    retrievedDocument, cancellationToken))
            {
                await retrievedContent.CopyToAsync(actualContent, cancellationToken);
            }

            await File.WriteAllTextAsync(
                Path.Combine(this.rootFolder, retrievedDocument.FileReference), "Changed", cancellationToken);

            ValueTask<Stream> retrieveChangedContentTask =
                documentOrchestrationService.RetrieveDocumentContentAsync(
                    retrievedDocument, cancellationToken);

            DocumentOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<DocumentOrchestrationValidationException>(
                    retrieveChangedContentTask.AsTask);

            // then
            actualContent.ToArray().Should().Equal(inputContent);
            actualException.InnerException.Data.Contains(nameof(Document.Hash)).Should().BeTrue();
        }

        public void Dispose() =>
            Directory.Delete(this.rootFolder, recursive: true);

        private IDocumentOrchestrationService CreateDocumentOrchestrationService(StorageBroker storageBroker)
        {
            var loggingBroker = new LoggingBroker(NullLogger<LoggingBroker>.Instance);
            var fileBroker = new FileBroker(new FileSystemStorageProvider(this.rootFolder));

            return new DocumentOrchestrationService(
                hashService: new HashService(new HashBroker(), loggingBroker),
                fileService: new FileService(fileBroker, loggingBroker),
                documentService: new DocumentService(storageBroker, new DateTimeBroker(), loggingBroker),
                loggingBroker: loggingBroker);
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
