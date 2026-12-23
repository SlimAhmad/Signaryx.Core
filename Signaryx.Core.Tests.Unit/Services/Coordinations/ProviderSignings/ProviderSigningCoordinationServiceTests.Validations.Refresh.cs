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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRefreshIfSigningSessionHasNoProviderAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            retrievedSigningSession.ProviderName = null;
            Guid someTenantId = retrievedSigningSession.TenantId;
            Guid someSigningSessionId = retrievedSigningSession.Id;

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
                    someTenantId, someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<SigningSession> refreshSigningSessionTask =
                this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            ProviderSigningCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationValidationException>(
                    refreshSigningSessionTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnRefreshIfSigningSessionIsNotSentAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            retrievedSigningSession.Status = SigningSessionStatus.Created;
            Guid someTenantId = retrievedSigningSession.TenantId;
            Guid someSigningSessionId = retrievedSigningSession.Id;

            var invalidProviderSigningCoordinationException =
                new InvalidProviderSigningCoordinationException(
                    message: "Provider signing is invalid, fix the errors and try again.");

            invalidProviderSigningCoordinationException.AddData(
                key: nameof(SigningSession.Status),
                values: "Signing session is not sent yet");

            var expectedException =
                new ProviderSigningCoordinationValidationException(
                    message: "Provider signing coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderSigningCoordinationException);

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<SigningSession> refreshSigningSessionTask =
                this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            ProviderSigningCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationValidationException>(
                    refreshSigningSessionTask.AsTask);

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
    }
}
