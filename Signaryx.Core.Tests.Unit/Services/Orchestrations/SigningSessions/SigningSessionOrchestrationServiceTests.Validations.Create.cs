// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfSigningSessionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<Participant> someParticipants = [];
            SigningSession nullSigningSession = null;

            var nullSigningSessionOrchestrationException =
                new NullSigningSessionOrchestrationException(
                    message: "Signing session is null.");

            var expectedException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullSigningSessionOrchestrationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionOrchestrationService.CreateSigningSessionAsync(
                    nullSigningSession, someParticipants, randomCancellationToken);

            SigningSessionOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
                    createSigningSessionTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnCreateIfParticipantsIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            List<Participant> nullParticipants = null;

            var nullSigningSessionOrchestrationException =
                new NullSigningSessionOrchestrationException(
                    message: "Participants are null.");

            var expectedException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullSigningSessionOrchestrationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionOrchestrationService.CreateSigningSessionAsync(
                    someSigningSession, nullParticipants, randomCancellationToken);

            SigningSessionOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
                    createSigningSessionTask.AsTask);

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
        [MemberData(nameof(InvalidParticipants), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnCreateIfParticipantsAreInvalidAndLogItAsync(
            List<Participant> invalidParticipants,
            string expectedMessage)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();

            var invalidSigningSessionOrchestrationException =
                new InvalidSigningSessionOrchestrationException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionOrchestrationException.AddData(
                key: "participants",
                values: expectedMessage);

            var expectedException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionOrchestrationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionOrchestrationService.CreateSigningSessionAsync(
                    someSigningSession, invalidParticipants, randomCancellationToken);

            SigningSessionOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
                    createSigningSessionTask.AsTask);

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
