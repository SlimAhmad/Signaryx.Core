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
        public async Task
            ShouldThrowValidationExceptionOnRetrieveSigningPageIfSigningSessionHasNoProviderAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            retrievedSigningSession.ProviderName = null;
            Guid someTenantId = retrievedSigningSession.TenantId;
            Guid someSigningSessionId = retrievedSigningSession.Id;
            Guid someParticipantId = Guid.NewGuid();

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
            ValueTask<Uri> retrieveSigningPageTask =
                this.providerSigningCoordinationService.RetrieveSigningPageAsync(
                    someTenantId, someSigningSessionId, someParticipantId, randomCancellationToken);

            ProviderSigningCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationValidationException>(
                    retrieveSigningPageTask.AsTask);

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

        [Theory]
        [InlineData(SigningSessionStatus.Created)]
        [InlineData(SigningSessionStatus.Completed)]
        [InlineData(SigningSessionStatus.Declined)]
        [InlineData(SigningSessionStatus.Expired)]
        [InlineData(SigningSessionStatus.Cancelled)]
        public async Task
            ShouldThrowValidationExceptionOnRetrieveSigningPageIfSigningSessionIsNotInProgressAndLogItAsync(
            SigningSessionStatus invalidStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            retrievedSigningSession.Status = invalidStatus;
            Guid someTenantId = retrievedSigningSession.TenantId;
            Guid someSigningSessionId = retrievedSigningSession.Id;
            Guid someParticipantId = Guid.NewGuid();

            var invalidProviderSigningCoordinationException =
                new InvalidProviderSigningCoordinationException(
                    message: "Provider signing is invalid, fix the errors and try again.");

            invalidProviderSigningCoordinationException.AddData(
                key: nameof(SigningSession.Status),
                values: "Signing session is not in progress");

            var expectedException =
                new ProviderSigningCoordinationValidationException(
                    message: "Provider signing coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderSigningCoordinationException);

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<Uri> retrieveSigningPageTask =
                this.providerSigningCoordinationService.RetrieveSigningPageAsync(
                    someTenantId, someSigningSessionId, someParticipantId, randomCancellationToken);

            ProviderSigningCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationValidationException>(
                    retrieveSigningPageTask.AsTask);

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
