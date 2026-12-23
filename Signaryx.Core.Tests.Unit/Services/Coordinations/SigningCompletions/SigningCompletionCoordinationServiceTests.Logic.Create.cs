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
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningCompletions
{
    public partial class SigningCompletionCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldCreateSignedDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateCompletedSigningSession();
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);

            List<SignatureField> retrievedSignatureFields =
                CreateSignedSignatureFields(retrievedSigningSession);

            Document otherDocument = CreateRandomDocument(retrievedSigningSession);
            // An application can choose any id, but that does not make its document the signed one.
            otherDocument.Id = inputSigningSessionId;
            otherDocument.Version = retrievedDocument.Version + 3;
            List<Document> retrievedDocuments = [otherDocument, retrievedDocument];
            var retrievedContent = new MemoryStream();
            var stampedContent = new MemoryStream();
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            var newDocument = new Document
            {
                Id = inputSigningSessionId,
                TenantId = retrievedDocument.TenantId,
                OriginalDocumentId = retrievedDocument.OriginalDocumentId,
                Version = otherDocument.Version + 1,
                Name = retrievedDocument.Name,
                ContentType = retrievedDocument.ContentType,
                SigningSessionId = inputSigningSessionId,
                CreatedDate = randomDateTimeOffset
            };

            Document addedDocument = newDocument.DeepClone();
            Document expectedDocument = addedDocument.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSignatureFields);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CanSealPdfsAsync(randomCancellationToken))
                    .ReturnsAsync(false);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken))
                    .ReturnsAsync(retrievedContent);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.StampSignatureFieldsAsync(
                    retrievedContent, retrievedSignatureFields, randomCancellationToken))
                    .ReturnsAsync(stampedContent);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.AddDocumentAsync(
                    It.Is(SameDocumentAs(newDocument)), stampedContent, randomCancellationToken))
                    .ReturnsAsync(addedDocument);

            // when
            Document actualDocument =
                await this.signingCompletionCoordinationService.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);
            retrievedContent.CanRead.Should().BeFalse();
            stampedContent.CanRead.Should().BeFalse();

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.StampSignatureFieldsAsync(
                    retrievedContent, retrievedSignatureFields, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.AddDocumentAsync(
                    It.Is(SameDocumentAs(newDocument)), stampedContent, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnSignedDocumentOnCreateIfItExistsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateCompletedSigningSession();
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);

            List<SignatureField> retrievedSignatureFields =
                CreateSignedSignatureFields(retrievedSigningSession);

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

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSignatureFields);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CanSealPdfsAsync(randomCancellationToken))
                    .ReturnsAsync(false);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            // when
            Document actualDocument =
                await this.signingCompletionCoordinationService.CreateSignedDocumentAsync(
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

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnDocumentOnCreateIfThereAreNoSignatureFieldsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateCompletedSigningSession();
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);

            List<SignatureField> noSignatureFields = [];
            List<Document> retrievedDocuments = [retrievedDocument];
            Document expectedDocument = retrievedDocument.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(noSignatureFields);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CanSealPdfsAsync(randomCancellationToken))
                    .ReturnsAsync(false);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            // when
            Document actualDocument =
                await this.signingCompletionCoordinationService.CreateSignedDocumentAsync(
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

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSealSignedDocumentOnCreateIfPdfsCanBeSealedAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateCompletedSigningSession();
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);

            List<SignatureField> retrievedSignatureFields =
                CreateSignedSignatureFields(retrievedSigningSession);

            List<Document> retrievedDocuments = [retrievedDocument];
            var retrievedContent = new MemoryStream();
            var stampedContent = new MemoryStream();
            var sealedContent = new MemoryStream();
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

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

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSignatureFields);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CanSealPdfsAsync(randomCancellationToken))
                    .ReturnsAsync(true);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken))
                    .ReturnsAsync(retrievedContent);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.StampSignatureFieldsAsync(
                    retrievedContent, retrievedSignatureFields, randomCancellationToken))
                    .ReturnsAsync(stampedContent);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SealPdfAsync(stampedContent, randomCancellationToken))
                    .ReturnsAsync(sealedContent);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.AddDocumentAsync(
                    It.Is(SameDocumentAs(newDocument)), sealedContent, randomCancellationToken))
                    .ReturnsAsync(addedDocument);

            // when
            Document actualDocument =
                await this.signingCompletionCoordinationService.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);
            retrievedContent.CanRead.Should().BeFalse();
            stampedContent.CanRead.Should().BeFalse();
            sealedContent.CanRead.Should().BeFalse();

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.StampSignatureFieldsAsync(
                    retrievedContent, retrievedSignatureFields, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.SealPdfAsync(stampedContent, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.AddDocumentAsync(
                    It.Is(SameDocumentAs(newDocument)), sealedContent, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData("application/pdf")]
        [InlineData("Application/PDF")]
        public async Task ShouldSealDocumentOnCreateIfThereAreNoSignatureFieldsAsync(string contentType)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateCompletedSigningSession();
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);
            retrievedDocument.ContentType = contentType;
            List<SignatureField> noSignatureFields = [];
            List<Document> retrievedDocuments = [retrievedDocument];
            var retrievedContent = new MemoryStream();
            var sealedContent = new MemoryStream();
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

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

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(noSignatureFields);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CanSealPdfsAsync(randomCancellationToken))
                    .ReturnsAsync(true);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken))
                    .ReturnsAsync(retrievedContent);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SealPdfAsync(retrievedContent, randomCancellationToken))
                    .ReturnsAsync(sealedContent);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.AddDocumentAsync(
                    It.Is(SameDocumentAs(newDocument)), sealedContent, randomCancellationToken))
                    .ReturnsAsync(addedDocument);

            // when
            Document actualDocument =
                await this.signingCompletionCoordinationService.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);
            retrievedContent.CanRead.Should().BeFalse();
            sealedContent.CanRead.Should().BeFalse();

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.SealPdfAsync(retrievedContent, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.AddDocumentAsync(
                    It.Is(SameDocumentAs(newDocument)), sealedContent, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnDocumentOnCreateIfItIsNotAPdfAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateCompletedSigningSession();
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);

            List<SignatureField> noSignatureFields = [];
            List<Document> retrievedDocuments = [retrievedDocument];
            Document expectedDocument = retrievedDocument.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(noSignatureFields);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CanSealPdfsAsync(randomCancellationToken))
                    .ReturnsAsync(true);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            // when
            Document actualDocument =
                await this.signingCompletionCoordinationService.CreateSignedDocumentAsync(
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

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnSealedDocumentOnCreateIfPdfsCanNoLongerBeSealedAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateCompletedSigningSession();
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);

            List<SignatureField> noSignatureFields = [];
            Document sealedDocument = CreateRandomDocument(retrievedSigningSession);
            sealedDocument.SigningSessionId = inputSigningSessionId;
            List<Document> retrievedDocuments = [retrievedDocument, sealedDocument];
            Document expectedDocument = sealedDocument.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(noSignatureFields);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CanSealPdfsAsync(randomCancellationToken))
                    .ReturnsAsync(false);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            // when
            Document actualDocument =
                await this.signingCompletionCoordinationService.CreateSignedDocumentAsync(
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

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.CanSealPdfsAsync(randomCancellationToken),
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

            SigningSession retrievedSigningSession = CreateCompletedSigningSession();
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);

            List<SignatureField> retrievedSignatureFields =
                CreateSignedSignatureFields(retrievedSigningSession);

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

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSignatureFields);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CanSealPdfsAsync(randomCancellationToken))
                    .ReturnsAsync(false);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            // when
            Document actualDocument =
                await this.signingCompletionCoordinationService.CreateSignedDocumentAsync(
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

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
