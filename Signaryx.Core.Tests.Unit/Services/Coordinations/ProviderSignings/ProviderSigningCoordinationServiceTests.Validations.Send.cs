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
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfSigningActionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningAction nullSigningAction = null;

            var nullProviderSigningCoordinationException =
                new NullProviderSigningCoordinationException(
                    message: "Signing action is null.");

            var expectedException =
                new ProviderSigningCoordinationValidationException(
                    message: "Provider signing coordination validation error occurred, fix the errors and try again.",
                    innerException: nullProviderSigningCoordinationException);

            // when
            ValueTask<SigningSession> sendSigningSessionTask =
                this.providerSigningCoordinationService.SendSigningSessionAsync(
                    nullSigningAction, randomCancellationToken);

            ProviderSigningCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationValidationException>(
                    sendSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfSigningSessionHasNoProviderAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            retrievedSigningSession.ProviderName = null;
            SigningAction someAction = CreateRandomSigningAction(retrievedSigningSession);

            var invalidProviderSigningCoordinationException =
                new InvalidProviderSigningCoordinationException(
                    message: "Provider signing is invalid, fix the errors and try again.");

            invalidProviderSigningCoordinationException.AddData(
                key: nameof(SigningSession.ProviderName),
                values: "Signing session has no provider");

            var expectedException =
                new ProviderSigningCoordinationValidationException(
                    message: "Provider signing coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderSigningCoordinationException);

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someAction.TenantId, someAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<SigningSession> sendSigningSessionTask =
                this.providerSigningCoordinationService.SendSigningSessionAsync(
                    someAction, randomCancellationToken);

            ProviderSigningCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationValidationException>(
                    sendSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someAction.TenantId, someAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfDocumentDoesNotMatchAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            SigningAction someAction = CreateRandomSigningAction(retrievedSigningSession);
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);
            retrievedDocument.TenantId = Guid.NewGuid();
            retrievedDocument.Hash = GetRandomString();
            retrievedDocument.ContentType = "image/png";

            var invalidProviderSigningCoordinationException =
                new InvalidProviderSigningCoordinationException(
                    message: "Provider signing is invalid, fix the errors and try again.");

            invalidProviderSigningCoordinationException.AddData(
                key: nameof(SigningSession.TenantId),
                values: "Document belongs to another tenant");

            invalidProviderSigningCoordinationException.AddData(
                key: nameof(SigningSession.DocumentHash),
                values: "Does not match the document");

            invalidProviderSigningCoordinationException.AddData(
                key: nameof(SigningSession.DocumentId),
                values: "Must be a PDF");

            var sequence = new MockSequence();

            var expectedException =
                new ProviderSigningCoordinationValidationException(
                    message: "Provider signing coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderSigningCoordinationException);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someAction.TenantId, someAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            // when
            ValueTask<SigningSession> sendSigningSessionTask =
                this.providerSigningCoordinationService.SendSigningSessionAsync(
                    someAction, randomCancellationToken);

            ProviderSigningCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationValidationException>(
                    sendSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someAction.TenantId, someAction.SigningSessionId, randomCancellationToken),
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
