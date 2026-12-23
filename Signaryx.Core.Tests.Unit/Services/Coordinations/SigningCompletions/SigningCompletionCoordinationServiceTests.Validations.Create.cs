// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Coordinations.SigningCompletions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningCompletions
{
    public partial class SigningCompletionCoordinationServiceTests
    {
        [Theory]
        [InlineData(SigningSessionStatus.Created)]
        [InlineData(SigningSessionStatus.InProgress)]
        [InlineData(SigningSessionStatus.Declined)]
        [InlineData(SigningSessionStatus.Expired)]
        [InlineData(SigningSessionStatus.Cancelled)]
        public async Task ShouldThrowValidationExceptionOnCreateIfSigningSessionIsNotCompletedAndLogItAsync(
            SigningSessionStatus status)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateCompletedSigningSession();
            retrievedSigningSession.Status = status;
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;

            var invalidSigningCompletionCoordinationException =
                new InvalidSigningCompletionCoordinationException(
                    message: "Signing completion is invalid, fix the errors and try again.");

            invalidSigningCompletionCoordinationException.AddData(
                key: nameof(SigningSession.Status),
                values: "Signing session is not completed");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCompletionCoordinationValidationException(
                    message: "Signing completion coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCompletionCoordinationException);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<Document> createSignedDocumentTask =
                this.signingCompletionCoordinationService.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            SigningCompletionCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningCompletionCoordinationValidationException>(
                    createSignedDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfDocumentDoesNotMatchAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateCompletedSigningSession();
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);
            retrievedDocument.TenantId = Guid.NewGuid();
            retrievedDocument.Hash = GetRandomString();

            var invalidSigningCompletionCoordinationException =
                new InvalidSigningCompletionCoordinationException(
                    message: "Signing completion is invalid, fix the errors and try again.");

            invalidSigningCompletionCoordinationException.AddData(
                key: nameof(SigningSession.TenantId),
                values: "Document belongs to another tenant");

            invalidSigningCompletionCoordinationException.AddData(
                key: nameof(SigningSession.DocumentHash),
                values: "Does not match the document");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCompletionCoordinationValidationException(
                    message: "Signing completion coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCompletionCoordinationException);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            // when
            ValueTask<Document> createSignedDocumentTask =
                this.signingCompletionCoordinationService.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            SigningCompletionCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningCompletionCoordinationValidationException>(
                    createSignedDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfSignatureIsMissingAndLogItAsync()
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

            retrievedSignatureFields[1].Image = null;
            retrievedSignatureFields[1].SignedDate = null;
            List<Document> retrievedDocuments = [retrievedDocument];

            var invalidSigningCompletionCoordinationException =
                new InvalidSigningCompletionCoordinationException(
                    message: "Signing completion is invalid, fix the errors and try again.");

            invalidSigningCompletionCoordinationException.AddData(
                key: nameof(SignatureField.SignedDate),
                values: "Signature is missing, repeat the signing of its participant");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCompletionCoordinationValidationException(
                    message: "Signing completion coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCompletionCoordinationException);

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
            ValueTask<Document> createSignedDocumentTask =
                this.signingCompletionCoordinationService.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            SigningCompletionCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningCompletionCoordinationValidationException>(
                    createSignedDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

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

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfProviderHandlesSigningSessionAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateCompletedSigningSession();
            retrievedSigningSession.ProviderName = GetRandomString();
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;

            var invalidSigningCompletionCoordinationException =
                new InvalidSigningCompletionCoordinationException(
                    message: "Signing completion is invalid, fix the errors and try again.");

            invalidSigningCompletionCoordinationException.AddData(
                key: nameof(SigningSession.ProviderName),
                values: $"Signing session is handled by {retrievedSigningSession.ProviderName}");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCompletionCoordinationValidationException(
                    message: "Signing completion coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCompletionCoordinationException);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<Document> createSignedDocumentTask =
                this.signingCompletionCoordinationService.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            SigningCompletionCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningCompletionCoordinationValidationException>(
                    createSignedDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
