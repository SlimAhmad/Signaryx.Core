// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureIdentities
{
    public partial class SignatureIdentityServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfSignatureIdentityIsNullAndLogItAsync()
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
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    nullSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(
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
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnAddIfSignatureIdentityIsInvalidAndLogItAsync(
            string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidSignatureIdentity = new SignatureIdentity
            {
                UserId = invalidText,
                Name = invalidText
            };

            var invalidSignatureIdentityException =
                new InvalidSignatureIdentityException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.Id),
                values: "Required");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.TenantId),
                values: "Required");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.UserId),
                values: "Required");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.Name),
                values: "Required");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.Image),
                values: "Required");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.EffectiveDate),
                values: "Required");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.CreatedDate),
                values: "Required");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    invalidSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(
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
        public async Task ShouldThrowValidationExceptionOnAddIfSignatureIdentityTextIsTooLongAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureIdentity invalidSignatureIdentity =
                CreateRandomSignatureIdentity(GetRandomDateTimeOffset());
            invalidSignatureIdentity.UserId = GetRandomStringWithLengthOf(256);
            invalidSignatureIdentity.Name = GetRandomStringWithLengthOf(256);
            invalidSignatureIdentity.Title = GetRandomStringWithLengthOf(256);

            var invalidSignatureIdentityException =
                new InvalidSignatureIdentityException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.UserId),
                values: "Must be 255 characters or fewer");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.Name),
                values: "Must be 255 characters or fewer");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.Title),
                values: "Must be 255 characters or fewer");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    invalidSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(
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
        public async Task ShouldThrowValidationExceptionOnAddIfImageIsNotSupportedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureIdentity invalidSignatureIdentity =
                CreateRandomSignatureIdentity(GetRandomDateTimeOffset());
            invalidSignatureIdentity.Image = Guid.NewGuid().ToByteArray();

            var invalidSignatureIdentityException =
                new InvalidSignatureIdentityException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.Image),
                values: "Must be a PNG or JPEG image");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    invalidSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(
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
        public async Task ShouldThrowValidationExceptionOnAddIfImageIsTooLargeAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureIdentity invalidSignatureIdentity =
                CreateRandomSignatureIdentity(GetRandomDateTimeOffset());
            byte[] invalidImage = CreateRandomImage();
            Array.Resize(ref invalidImage, newSize: (1024 * 1024) + 1);
            invalidSignatureIdentity.Image = invalidImage;

            var invalidSignatureIdentityException =
                new InvalidSignatureIdentityException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.Image),
                values: "Must be 1 MB or smaller");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    invalidSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(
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
        public async Task ShouldThrowValidationExceptionOnAddIfSignatureIdentityIsRevokedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureIdentity invalidSignatureIdentity =
                CreateRandomSignatureIdentity(GetRandomDateTimeOffset());
            invalidSignatureIdentity.RevokedDate = GetRandomDateTimeOffset();

            var invalidSignatureIdentityException =
                new InvalidSignatureIdentityException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.RevokedDate),
                values: "Must be empty when added");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    invalidSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(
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
        public async Task ShouldThrowValidationExceptionOnAddIfCreatedDateIsNotRecentAndLogItAsync(int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            SignatureIdentity invalidSignatureIdentity = CreateRandomSignatureIdentity(invalidDate);

            var invalidSignatureIdentityException =
                new InvalidSignatureIdentityException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.CreatedDate),
                values: "Date is not recent");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    invalidSignatureIdentity, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(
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
