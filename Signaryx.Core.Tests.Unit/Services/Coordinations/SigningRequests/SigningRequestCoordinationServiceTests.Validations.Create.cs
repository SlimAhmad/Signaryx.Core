// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfSigningSessionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<Participant> someParticipants = CreateRandomParticipants();
            SigningSession nullSigningSession = null;

            var nullSigningRequestCoordinationException =
                new NullSigningRequestCoordinationException(
                    message: "Signing session is null.");

            var expectedException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: nullSigningRequestCoordinationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    nullSigningSession, someParticipants, randomCancellationToken);

            SigningRequestCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationValidationException>(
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
