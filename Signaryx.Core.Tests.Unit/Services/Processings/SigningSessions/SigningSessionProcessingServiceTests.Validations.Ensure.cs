// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SigningSessions
{
    public partial class SigningSessionProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnEnsureIfSigningSessionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession nullSigningSession = null;

            var nullSigningSessionProcessingException =
                new NullSigningSessionProcessingException(
                    message: "Signing session is null.");

            var expectedException =
                new SigningSessionProcessingValidationException(
                    message: "Signing session processing validation error occurred, fix the errors and try again.",
                    innerException: nullSigningSessionProcessingException);

            // when
            ValueTask<SigningSession> ensureSigningSessionTask =
                this.signingSessionProcessingService.EnsureSigningSessionAsync(
                    nullSigningSession, randomCancellationToken);

            SigningSessionProcessingValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingValidationException>(
                    ensureSigningSessionTask.AsTask);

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
