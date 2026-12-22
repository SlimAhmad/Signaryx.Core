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
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureFields
{
    public partial class SignatureFieldServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfSignatureFieldIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureField nullSignatureField = null;

            var nullSignatureFieldException =
                new NullSignatureFieldException(
                    message: "Signature field is null.");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: nullSignatureFieldException);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    nullSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfSignatureFieldIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidSignatureField = new SignatureField();
            invalidSignatureField.Image = CreateRandomImage();

            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Id),
                values: "Required");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.SignedDate),
                values: "Required");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldException);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    invalidSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(-61)]
        [InlineData(61)]
        public async Task ShouldThrowValidationExceptionOnModifyIfSignedDateIsNotRecentAndLogItAsync(int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            SignatureField invalidSignatureField = CreateRandomModifiedSignatureField(invalidDate);

            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.SignedDate),
                values: "Date is not recent");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    invalidSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfSignatureFieldIsNotFoundAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField someSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            SignatureField noSignatureField = null;

            var notFoundSignatureFieldException =
                new NotFoundSignatureFieldException(
                    message: $"Signature field with id {someSignatureField.Id} was not found.");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: notFoundSignatureFieldException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken))
                    .ReturnsAsync(noSignatureField);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    someSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldValidationException))),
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
            SignatureField invalidSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);

            SignatureField storageSignatureField =
                CreateRandomSignatureField(randomDateTimeOffset.AddDays(-2));

            storageSignatureField.Id = invalidSignatureField.Id;

            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.TenantId),
                values: "Must not change");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.SigningSessionId),
                values: "Must not change");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.ParticipantId),
                values: "Must not change");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.PageNumber),
                values: "Must not change");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Left),
                values: "Must not change");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Top),
                values: "Must not change");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Width),
                values: "Must not change");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Height),
                values: "Must not change");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.CreatedDate),
                values: "Must not change");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldByIdAsync(invalidSignatureField.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureField);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    invalidSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldByIdAsync(invalidSignatureField.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfImageIsMissingAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField invalidSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            invalidSignatureField.Image = [];

            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Image),
                values: "Required");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldException);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    invalidSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfImageIsNotSupportedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField invalidSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            invalidSignatureField.Image = Guid.NewGuid().ToByteArray();

            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Image),
                values: "Must be a PNG or JPEG image");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldException);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    invalidSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfImageIsTooLargeAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField invalidSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            byte[] invalidImage = CreateRandomImage();
            Array.Resize(ref invalidImage, newSize: (1024 * 1024) + 1);
            invalidSignatureField.Image = invalidImage;

            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Image),
                values: "Must be 1 MB or smaller");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldException);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    invalidSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfSignatureFieldIsAlreadySignedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField invalidSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            SignatureField storageSignatureField = invalidSignatureField.DeepClone();

            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.SignedDate),
                values: "Already signed");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldByIdAsync(invalidSignatureField.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureField);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    invalidSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldByIdAsync(invalidSignatureField.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
