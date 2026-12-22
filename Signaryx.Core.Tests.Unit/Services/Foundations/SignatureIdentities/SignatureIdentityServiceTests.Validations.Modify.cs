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
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureIdentities
{
    public partial class SignatureIdentityServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfSignatureIdentityIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureIdentity nullSignatureIdentity = null;

            var nullSignatureIdentityException =
                new NullSignatureIdentityException(
                    message: "Signature identity is null.");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: nullSignatureIdentityException);

            // when
            ValueTask<SignatureIdentity> modifySignatureIdentityTask =
                this.signatureIdentityService.ModifySignatureIdentityAsync(
                    nullSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    modifySignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfSignatureIdentityIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidSignatureIdentity = new SignatureIdentity();

            var invalidSignatureIdentityException =
                new InvalidSignatureIdentityException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.Id),
                values: "Required");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.RevokedDate),
                values: "Required");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityException);

            // when
            ValueTask<SignatureIdentity> modifySignatureIdentityTask =
                this.signatureIdentityService.ModifySignatureIdentityAsync(
                    invalidSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    modifySignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(-61)]
        [InlineData(61)]
        public async Task ShouldThrowValidationExceptionOnModifyIfRevokedDateIsNotRecentAndLogItAsync(
            int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);

            SignatureIdentity invalidSignatureIdentity =
                CreateRandomRevokedSignatureIdentity(invalidDate);

            var invalidSignatureIdentityException =
                new InvalidSignatureIdentityException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.RevokedDate),
                values: "Date is not recent");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<SignatureIdentity> modifySignatureIdentityTask =
                this.signatureIdentityService.ModifySignatureIdentityAsync(
                    invalidSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    modifySignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfSignatureIdentityIsNotFoundAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SignatureIdentity someSignatureIdentity =
                CreateRandomRevokedSignatureIdentity(randomDateTimeOffset);

            SignatureIdentity noSignatureIdentity = null;

            var notFoundSignatureIdentityException =
                new NotFoundSignatureIdentityException(
                    message: $"Signature identity with id {someSignatureIdentity.Id} was not found.");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: notFoundSignatureIdentityException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentity.Id, randomCancellationToken))
                    .ReturnsAsync(noSignatureIdentity);

            // when
            ValueTask<SignatureIdentity> modifySignatureIdentityTask =
                this.signatureIdentityService.ModifySignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    modifySignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentity.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityValidationException))),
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

            SignatureIdentity invalidSignatureIdentity =
                CreateRandomRevokedSignatureIdentity(randomDateTimeOffset);

            SignatureIdentity storageSignatureIdentity =
                CreateRandomSignatureIdentity(randomDateTimeOffset.AddDays(-2));

            storageSignatureIdentity.Id = invalidSignatureIdentity.Id;

            var invalidSignatureIdentityException =
                new InvalidSignatureIdentityException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.TenantId),
                values: "Must not change");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.UserId),
                values: "Must not change");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.Name),
                values: "Must not change");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.Title),
                values: "Must not change");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.Image),
                values: "Must not change");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.EffectiveDate),
                values: "Must not change");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.CreatedDate),
                values: "Must not change");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureIdentityByIdAsync(invalidSignatureIdentity.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureIdentity);

            // when
            ValueTask<SignatureIdentity> modifySignatureIdentityTask =
                this.signatureIdentityService.ModifySignatureIdentityAsync(
                    invalidSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    modifySignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(invalidSignatureIdentity.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfSignatureIdentityIsAlreadyRevokedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SignatureIdentity invalidSignatureIdentity =
                CreateRandomRevokedSignatureIdentity(randomDateTimeOffset);

            SignatureIdentity storageSignatureIdentity = invalidSignatureIdentity.DeepClone();
            storageSignatureIdentity.RevokedDate = randomDateTimeOffset.AddHours(-1);

            var invalidSignatureIdentityException =
                new InvalidSignatureIdentityException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.RevokedDate),
                values: "Already revoked");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureIdentityByIdAsync(invalidSignatureIdentity.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureIdentity);

            // when
            ValueTask<SignatureIdentity> modifySignatureIdentityTask =
                this.signatureIdentityService.ModifySignatureIdentityAsync(
                    invalidSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    modifySignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(invalidSignatureIdentity.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
