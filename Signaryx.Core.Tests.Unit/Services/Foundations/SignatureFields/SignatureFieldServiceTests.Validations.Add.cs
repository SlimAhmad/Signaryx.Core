// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureFields
{
    public partial class SignatureFieldServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfSignatureFieldIsNullAndLogItAsync()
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
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    nullSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    addSignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfSignatureFieldIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidSignatureField = new SignatureField();

            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Id),
                values: "Required");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.TenantId),
                values: "Required");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.SigningSessionId),
                values: "Required");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.ParticipantId),
                values: "Required");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.PageNumber),
                values: "Must be 1 or higher");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Width),
                values: "Must be more than 0 and stay on the page");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Height),
                values: "Must be more than 0 and stay on the page");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.CreatedDate),
                values: "Required");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldException);

            // when
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    invalidSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    addSignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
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
        [InlineData(-0.01)]
        [InlineData(double.NaN)]
        public async Task ShouldThrowValidationExceptionOnAddIfPositionIsOffThePageAndLogItAsync(double invalidPosition)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureField invalidSignatureField = CreateRandomSignatureField(GetRandomDateTimeOffset());
            invalidSignatureField.Left = invalidPosition;
            invalidSignatureField.Top = invalidPosition;

            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Left),
                values: "Must be from 0 up to 1");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Top),
                values: "Must be from 0 up to 1");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldException);

            // when
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    invalidSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    addSignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfAlreadySignedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureField invalidSignatureField = CreateRandomSignatureField(GetRandomDateTimeOffset());
            invalidSignatureField.Image = CreateRandomImage();
            invalidSignatureField.SignedDate = invalidSignatureField.CreatedDate;

            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.Image),
                values: "Must be empty when added");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.SignedDate),
                values: "Must be empty when added");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldException);

            // when
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    invalidSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    addSignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfCreatedDateIsNotRecentAndLogItAsync(int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            SignatureField invalidSignatureField = CreateRandomSignatureField(invalidDate);

            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.CreatedDate),
                values: "Date is not recent");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    invalidSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    addSignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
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
