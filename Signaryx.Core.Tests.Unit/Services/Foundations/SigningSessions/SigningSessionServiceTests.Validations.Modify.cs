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

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfSigningSessionIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidSigningSession = new SigningSession();

            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.Id),
                values: "Required");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.UpdatedDate),
                values: "Required");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionException);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    invalidSigningSession, randomCancellationToken);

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

        [Theory]
        [InlineData(-61)]
        [InlineData(61)]
        public async Task ShouldThrowValidationExceptionOnModifyIfUpdatedDateIsNotRecentAndLogItAsync(
            int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            SigningSession invalidSigningSession = CreateRandomModifiedSigningSession(invalidDate);

            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.UpdatedDate),
                values: "Date is not recent");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    invalidSigningSession, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    modifySigningSessionTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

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

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfSigningSessionIsNotFoundAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningSession someSigningSession = CreateRandomModifiedSigningSession(randomDateTimeOffset);
            SigningSession noSigningSession = null;

            var notFoundSigningSessionException =
                new NotFoundSigningSessionException(
                    message: $"Signing session with id {someSigningSession.Id} was not found.");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: notFoundSigningSessionException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(noSigningSession);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    someSigningSession, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    modifySigningSessionTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken),
                    Times.Once);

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

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfOtherDetailsChangedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningSession invalidSigningSession = CreateRandomModifiedSigningSession(randomDateTimeOffset);

            SigningSession storageSigningSession =
                CreateRandomSigningSession(randomDateTimeOffset.AddDays(-2));

            storageSigningSession.Id = invalidSigningSession.Id;

            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.TenantId),
                values: "Must not change");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.DocumentId),
                values: "Must not change");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.DocumentHash),
                values: "Must not change");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.ExpirationDate),
                values: "Must not change");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.ProviderName),
                values: "Must not change");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.CreatedBy),
                values: "Must not change");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.CreatedDate),
                values: "Must not change");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(invalidSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningSession);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    invalidSigningSession, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    modifySigningSessionTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(invalidSigningSession.Id, randomCancellationToken),
                    Times.Once);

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
