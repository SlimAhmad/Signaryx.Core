// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfSigningCodeIsNullAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningCode nullSigningCode = null;

            var nullSigningCodeException =
                new NullSigningCodeException(
                    message: "Signing code is null.");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: nullSigningCodeException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    nullSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnAddIfSigningCodeIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidSigningCode = new SigningCode();
            invalidSigningCode.Hash = invalidText;

            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.Id),
                values: "Required");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.TenantId),
                values: "Required");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.SigningSessionId),
                values: "Required");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.ParticipantId),
                values: "Required");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.SendNumber),
                values: "Must be 1 or more");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.Hash),
                values: "Required");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.ExpirationDate),
                values: "Required");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.CreatedDate),
                values: "Required");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    invalidSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfHashIsTooLongAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningCode invalidSigningCode = CreateRandomSigningCode(GetRandomDateTimeOffset());
            invalidSigningCode.Hash = GetRandomStringWithLengthOf(256);

            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.Hash),
                values: "Must be 255 characters or fewer");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    invalidSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfExpirationDateIsNotAfterCreatedDateAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningCode invalidSigningCode = CreateRandomSigningCode(GetRandomDateTimeOffset());
            invalidSigningCode.ExpirationDate = invalidSigningCode.CreatedDate;

            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.ExpirationDate),
                values: "Must be after CreatedDate");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    invalidSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfAlreadyAttemptedAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningCode invalidSigningCode = CreateRandomSigningCode(GetRandomDateTimeOffset());
            invalidSigningCode.FailedAttempts = 1;
            invalidSigningCode.Status = SigningCodeStatus.Used;
            invalidSigningCode.AttemptedDate = invalidSigningCode.CreatedDate;

            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.FailedAttempts),
                values: "Must be 0 when added");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.Status),
                values: "Must be Pending when added");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.AttemptedDate),
                values: "Must be empty when added");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    invalidSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeValidationException))),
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
            SigningCode invalidSigningCode = CreateRandomSigningCode(invalidDate);

            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.CreatedDate),
                values: "Date is not recent");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    invalidSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
