// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfSigningCodeIsNullAndLogItAsync()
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
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    nullSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnModifyIfSigningCodeIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidSigningCode = new SigningCode();

            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.Id),
                values: "Required");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.AttemptedDate),
                values: "Required");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeException);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    invalidSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnModifyIfAttemptedDateIsNotRecentAndLogItAsync(
            int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            SigningCode invalidSigningCode = CreateRandomModifiedSigningCode(invalidDate);

            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.AttemptedDate),
                values: "Date is not recent");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    invalidSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnModifyIfSigningCodeIsNotFoundAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode someSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);
            SigningCode noSigningCode = null;

            var notFoundSigningCodeException =
                new NotFoundSigningCodeException(
                    message: $"Signing code with id {someSigningCode.Id} was not found.");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: notFoundSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken))
                    .ReturnsAsync(noSigningCode);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnModifyIfOtherDetailsChangedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode invalidSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);

            SigningCode storageSigningCode =
                CreateRandomSigningCode(randomDateTimeOffset.AddDays(-2));

            storageSigningCode.Id = invalidSigningCode.Id;

            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.TenantId),
                values: "Must not change");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.SigningSessionId),
                values: "Must not change");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.ParticipantId),
                values: "Must not change");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.Hash),
                values: "Must not change");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.ExpirationDate),
                values: "Must not change");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.CreatedDate),
                values: "Must not change");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(invalidSigningCode.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningCode);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    invalidSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodeByIdAsync(invalidSigningCode.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnModifyIfSigningCodeIsAlreadyUsedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode invalidSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);
            SigningCode storageSigningCode = invalidSigningCode.DeepClone();

            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.Status),
                values: "Already used");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(invalidSigningCode.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningCode);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    invalidSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodeByIdAsync(invalidSigningCode.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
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
        [InlineData(SigningCodeStatus.Used, 1)]
        [InlineData(SigningCodeStatus.Pending, 0)]
        [InlineData(SigningCodeStatus.Pending, 2)]
        [InlineData(SigningCodeStatus.Pending, -1)]
        public async Task ShouldThrowValidationExceptionOnModifyIfFailedAttemptsIsNotCountedAndLogItAsync(
            SigningCodeStatus status, int change)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode invalidSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);
            invalidSigningCode.Status = status;
            SigningCode storageSigningCode = CreateStorageSigningCode(invalidSigningCode);
            invalidSigningCode.FailedAttempts = storageSigningCode.FailedAttempts + change;

            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.FailedAttempts),
                values: "Must go up by 1 after a wrong code only");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(invalidSigningCode.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningCode);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    invalidSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodeByIdAsync(invalidSigningCode.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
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
