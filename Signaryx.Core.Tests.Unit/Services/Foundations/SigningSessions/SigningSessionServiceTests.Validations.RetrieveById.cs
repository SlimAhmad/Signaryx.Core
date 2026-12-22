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
        public async Task ShouldThrowValidationExceptionOnRetrieveByIdIfIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidSigningSessionId = Guid.Empty;

            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.Id),
                values: "Required");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionException);

            // when
            ValueTask<SigningSession> retrieveSigningSessionByIdTask =
                this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    invalidSigningSessionId, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    retrieveSigningSessionByIdTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningSessionValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveByIdIfSigningSessionIsNotFoundAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            SigningSession noSigningSession = null;

            var notFoundSigningSessionException =
                new NotFoundSigningSessionException(
                    message: $"Signing session with id {someSigningSessionId} was not found.");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: notFoundSigningSessionException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(noSigningSession);

            // when
            ValueTask<SigningSession> retrieveSigningSessionByIdTask =
                this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    someSigningSessionId, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    retrieveSigningSessionByIdTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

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
