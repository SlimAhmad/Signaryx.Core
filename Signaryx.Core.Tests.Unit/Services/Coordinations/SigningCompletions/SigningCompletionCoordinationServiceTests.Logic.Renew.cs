// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningCompletions
{
    public partial class SigningCompletionCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldRenewSignedDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateCompletedSigningSession();
            Document retrievedDocument = CreateRandomDocument(someSigningSession);
            retrievedDocument.SigningSessionId = someSigningSession.Id;
            Guid inputTenantId = retrievedDocument.TenantId;
            Guid inputDocumentId = retrievedDocument.Id;
            Document otherDocument = CreateRandomDocument(someSigningSession);
            otherDocument.Version = retrievedDocument.Version + 3;
            List<Document> retrievedDocuments = [otherDocument, retrievedDocument];
            var retrievedContent = new MemoryStream();
            var renewedContent = new MemoryStream();
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            var newDocument = new Document
            {
                TenantId = retrievedDocument.TenantId,
                OriginalDocumentId = retrievedDocument.OriginalDocumentId,
                Version = otherDocument.Version + 1,
                Name = retrievedDocument.Name,
                ContentType = retrievedDocument.ContentType,
                SigningSessionId = retrievedDocument.SigningSessionId,
                CreatedDate = randomDateTimeOffset
            };

            Document addedDocument = CreateRandomDocument(someSigningSession);
            Document expectedDocument = addedDocument.DeepClone();
            var sequence = new MockSequence();

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(inputDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken))
                    .ReturnsAsync(retrievedContent);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RenewPdfSealAsync(retrievedContent, randomCancellationToken))
                    .ReturnsAsync(renewedContent);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.AddDocumentAsync(
                    It.Is(SameNewDocumentAs(newDocument)), renewedContent, randomCancellationToken))
                    .ReturnsAsync(addedDocument);

            // when
            Document actualDocument =
                await this.signingCompletionCoordinationService.RenewSignedDocumentAsync(
                    inputTenantId, inputDocumentId, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);
            retrievedContent.CanRead.Should().BeFalse();
            renewedContent.CanRead.Should().BeFalse();

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(inputDocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RenewPdfSealAsync(retrievedContent, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.AddDocumentAsync(
                    It.Is(SameNewDocumentAs(newDocument)), renewedContent, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnNewestSignedDocumentOnRenewIfItWasRenewedAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateCompletedSigningSession();
            Document retrievedDocument = CreateRandomDocument(someSigningSession);
            retrievedDocument.SigningSessionId = someSigningSession.Id;
            Guid inputTenantId = retrievedDocument.TenantId;
            Guid inputDocumentId = retrievedDocument.Id;
            Document renewedDocument = CreateRandomDocument(someSigningSession);
            renewedDocument.Version = retrievedDocument.Version + 1;
            renewedDocument.SigningSessionId = retrievedDocument.SigningSessionId;
            List<Document> retrievedDocuments = [retrievedDocument, renewedDocument];
            Document expectedDocument = renewedDocument.DeepClone();
            var sequence = new MockSequence();

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(inputDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            // when
            Document actualDocument =
                await this.signingCompletionCoordinationService.RenewSignedDocumentAsync(
                    inputTenantId, inputDocumentId, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(inputDocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
