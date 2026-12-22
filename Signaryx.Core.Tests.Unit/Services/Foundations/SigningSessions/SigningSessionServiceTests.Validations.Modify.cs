// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningSessions
{
    public partial class SigningSessionServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfSigningSessionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession nullSigningSession = null;

            var nullSigningSessionException =
                new NullSigningSessionException(
                    message: "Signing session is null.");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: nullSigningSessionException);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    nullSigningSession, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    modifySigningSessionTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningSessionAsync(
                    It.IsAny<SigningSession>(), It.IsAny<SigningSession>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningSessionValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
