// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveSignerIfSigningActionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningAction nullSigningAction = null;

            var nullSigningSessionOrchestrationException =
                new NullSigningSessionOrchestrationException(
                    message: "Signing action is null.");

            var expectedException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullSigningSessionOrchestrationException);

            // when
            ValueTask<Participant> retrieveSignerTask =
                this.signingSessionOrchestrationService.RetrieveSignerAsync(
                    nullSigningAction, randomCancellationToken);

            SigningSessionOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
                    retrieveSignerTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnRetrieveSignerIfSigningActionIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidSigningAction = new SigningAction { ActorId = invalidText };

            var invalidSigningSessionOrchestrationException =
                new InvalidSigningSessionOrchestrationException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningAction.TenantId),
                values: "Required");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningAction.SigningSessionId),
                values: "Required");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningAction.ParticipantId),
                values: "Required");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningAction.ActorId),
                values: "Required");

            var expectedException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionOrchestrationException);

            // when
            ValueTask<Participant> retrieveSignerTask =
                this.signingSessionOrchestrationService.RetrieveSignerAsync(
                    invalidSigningAction, randomCancellationToken);

            SigningSessionOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
                    retrieveSignerTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
