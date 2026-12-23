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

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldCreateSignedDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.Completed);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            List<Document> retrievedDocuments = [retrievedDocument];
            var signedContent = new MemoryStream();

            var newDocument = new Document
            {
                Id = inputSigningSessionId,
                TenantId = retrievedDocument.TenantId,
                OriginalDocumentId = retrievedDocument.OriginalDocumentId,
                Version = retrievedDocument.Version + 1,
                Name = retrievedDocument.Name,
                ContentType = retrievedDocument.ContentType,
                SigningSessionId = inputSigningSessionId,
                CreatedDate = randomDateTimeOffset
            };

            Document addedDocument = newDocument.DeepClone();
            Document expectedDocument = addedDocument.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            this.providerRequestOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignedDocumentAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(signedContent);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.AddDocumentAsync(
                    It.Is(SameAs(newDocument)), signedContent, randomCancellationToken))
                    .ReturnsAsync(addedDocument);

            // when
            Document actualDocument =
                await this.providerSigningCoordinationService.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);
            signedContent.CanRead.Should().BeFalse();

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                    Times.Once);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignedDocumentAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.AddDocumentAsync(
                    It.Is(SameAs(newDocument)), signedContent, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnSignedDocumentOnCreateIfItExistsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.Completed);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);
            Document signedDocument = CreateRandomDocument(retrievedSigningSession);
            signedDocument.SigningSessionId = inputSigningSessionId;
            List<Document> retrievedDocuments = [retrievedDocument, signedDocument];
            Document expectedDocument = signedDocument.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            // when
            Document actualDocument =
                await this.providerSigningCoordinationService.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnNewestSignedDocumentOnCreateIfItWasRenewedAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.Completed);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);
            Document signedDocument = CreateRandomDocument(retrievedSigningSession);
            signedDocument.SigningSessionId = inputSigningSessionId;
            Document renewedDocument = CreateRandomDocument(retrievedSigningSession);
            renewedDocument.Version = signedDocument.Version + 1;
            renewedDocument.SigningSessionId = inputSigningSessionId;
            List<Document> retrievedDocuments = [signedDocument, renewedDocument, retrievedDocument];
            Document expectedDocument = renewedDocument.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            // when
            Document actualDocument =
                await this.providerSigningCoordinationService.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
