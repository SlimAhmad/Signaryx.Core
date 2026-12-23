// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateSignedIfSigningSessionIsNotCompletedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            retrievedSigningSession.Status = SigningSessionStatus.InProgress;
            retrievedSigningSession.ProviderName = null;
            Guid someTenantId = retrievedSigningSession.TenantId;
            Guid someSigningSessionId = retrievedSigningSession.Id;

            var invalidProviderSigningCoordinationException =
                new InvalidProviderSigningCoordinationException(
                    message: "Provider signing is invalid, fix the errors and try again.");

            invalidProviderSigningCoordinationException.AddData(
                key: nameof(SigningSession.ProviderName),
                values: "Signing session has no provider");

            invalidProviderSigningCoordinationException.AddData(
                key: nameof(SigningSession.Status),
                values: "Signing session is not completed");

            var expectedException =
                new ProviderSigningCoordinationValidationException(
                    message: "Provider signing coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderSigningCoordinationException);

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<Document> createSignedDocumentTask =
                this.providerSigningCoordinationService.CreateSignedDocumentAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            ProviderSigningCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationValidationException>(
                    createSignedDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateSignedIfDocumentDoesNotMatchAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            retrievedSigningSession.Status = SigningSessionStatus.Completed;
            Guid someTenantId = retrievedSigningSession.TenantId;
            Guid someSigningSessionId = retrievedSigningSession.Id;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);
            retrievedDocument.Hash = GetRandomString();

            var invalidProviderSigningCoordinationException =
                new InvalidProviderSigningCoordinationException(
                    message: "Provider signing is invalid, fix the errors and try again.");

            invalidProviderSigningCoordinationException.AddData(
                key: nameof(SigningSession.DocumentHash),
                values: "Does not match the document");

            var sequence = new MockSequence();

            var expectedException =
                new ProviderSigningCoordinationValidationException(
                    message: "Provider signing coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderSigningCoordinationException);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            // when
            ValueTask<Document> createSignedDocumentTask =
                this.providerSigningCoordinationService.CreateSignedDocumentAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            ProviderSigningCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationValidationException>(
                    createSignedDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken),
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
    }
}
