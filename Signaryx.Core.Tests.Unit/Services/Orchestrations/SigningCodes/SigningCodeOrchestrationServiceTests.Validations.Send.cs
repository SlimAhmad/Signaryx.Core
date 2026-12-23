// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningCodes
{
    public partial class SigningCodeOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfParticipantIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant nullParticipant = null;

            var nullSigningCodeOrchestrationException =
                new NullSigningCodeOrchestrationException(
                    message: "Participant is null.");

            var expectedException =
                new SigningCodeOrchestrationValidationException(
                    message: "Signing code orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullSigningCodeOrchestrationException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeOrchestrationService.SendSigningCodeAsync(
                    nullParticipant, randomCancellationToken);

            SigningCodeOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationValidationException>(
                    sendSigningCodeTask.AsTask);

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
