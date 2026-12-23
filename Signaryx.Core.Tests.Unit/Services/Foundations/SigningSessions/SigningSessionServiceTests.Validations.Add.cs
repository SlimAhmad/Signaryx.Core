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
        public async Task ShouldThrowValidationExceptionOnAddIfSigningSessionIsNullAndLogItAsync()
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
            ValueTask<SigningSession> addSigningSessionTask =
                this.signingSessionService.AddSigningSessionAsync(
                    nullSigningSession, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    addSigningSessionTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningSessionAsync(
                    It.IsAny<SigningSession>(), It.IsAny<CancellationToken>()),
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
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnAddIfSigningSessionIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidSigningSession = new SigningSession
            {
                DocumentHash = invalidText,
                CreatedBy = invalidText
            };

            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.Id),
                values: "Required");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.TenantId),
                values: "Required");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.DocumentId),
                values: "Required");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.DocumentHash),
                values: "Must be a lowercase SHA-256 hash");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.CreatedBy),
                values: "Required");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.CreatedDate),
                values: "Required");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.UpdatedDate),
                values: "Required");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionException);

            // when
            ValueTask<SigningSession> addSigningSessionTask =
                this.signingSessionService.AddSigningSessionAsync(
                    invalidSigningSession, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    addSigningSessionTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningSessionAsync(
                    It.IsAny<SigningSession>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfCreatedByIsTooLongAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession invalidSigningSession = CreateRandomSigningSession(GetRandomDateTimeOffset());
            invalidSigningSession.CreatedBy = GetRandomStringWithLengthOf(256);

            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.CreatedBy),
                values: "Must be 255 characters or fewer");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionException);

            // when
            ValueTask<SigningSession> addSigningSessionTask =
                this.signingSessionService.AddSigningSessionAsync(
                    invalidSigningSession, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    addSigningSessionTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningSessionAsync(
                    It.IsAny<SigningSession>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfStatusIsNotCreatedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession invalidSigningSession = CreateRandomSigningSession(GetRandomDateTimeOffset());
            invalidSigningSession.Status = SigningSessionStatus.InProgress;

            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.Status),
                values: "Must be Created when added");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionException);

            // when
            ValueTask<SigningSession> addSigningSessionTask =
                this.signingSessionService.AddSigningSessionAsync(
                    invalidSigningSession, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    addSigningSessionTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningSessionAsync(
                    It.IsAny<SigningSession>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfDatesDoNotAgreeAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession invalidSigningSession = CreateRandomSigningSession(GetRandomDateTimeOffset());
            DateTimeOffset createdDate = invalidSigningSession.CreatedDate;
            invalidSigningSession.ExpirationDate = createdDate;
            invalidSigningSession.UpdatedDate = createdDate.AddSeconds(1);

            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.ExpirationDate),
                values: "Must be after CreatedDate");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.UpdatedDate),
                values: "Must be the same as CreatedDate");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionException);

            // when
            ValueTask<SigningSession> addSigningSessionTask =
                this.signingSessionService.AddSigningSessionAsync(
                    invalidSigningSession, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    addSigningSessionTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningSessionAsync(
                    It.IsAny<SigningSession>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfCreatedDateIsNotRecentAndLogItAsync(int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            SigningSession invalidSigningSession = CreateRandomSigningSession(invalidDate);

            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.CreatedDate),
                values: "Date is not recent");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<SigningSession> addSigningSessionTask =
                this.signingSessionService.AddSigningSessionAsync(
                    invalidSigningSession, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    addSigningSessionTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningSessionAsync(
                    It.IsAny<SigningSession>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfProviderNameIsTooLongAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession invalidSigningSession = CreateRandomSigningSession(GetRandomDateTimeOffset());
            invalidSigningSession.ProviderName = GetRandomStringWithLengthOf(101);

            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.ProviderName),
                values: "Must be 100 characters or fewer");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionException);

            // when
            ValueTask<SigningSession> addSigningSessionTask =
                this.signingSessionService.AddSigningSessionAsync(
                    invalidSigningSession, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    addSigningSessionTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningSessionAsync(
                    It.IsAny<SigningSession>(), It.IsAny<CancellationToken>()),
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
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnAddIfProviderNameIsBlankAndLogItAsync(string blankText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession invalidSigningSession = CreateRandomSigningSession(GetRandomDateTimeOffset());
            invalidSigningSession.ProviderName = blankText;

            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.ProviderName),
                values: "Must be null or the name of a provider");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionException);

            // when
            ValueTask<SigningSession> addSigningSessionTask =
                this.signingSessionService.AddSigningSessionAsync(
                    invalidSigningSession, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    addSigningSessionTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningSessionAsync(
                    It.IsAny<SigningSession>(), It.IsAny<CancellationToken>()),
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
