// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.ProviderRequests
{
    public partial class ProviderRequestServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfProviderRequestIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ProviderRequest nullProviderRequest = null;

            var nullProviderRequestException =
                new NullProviderRequestException(
                    message: "Provider request is null.");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: nullProviderRequestException);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    nullProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedProviderRequestValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfProviderRequestIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidProviderRequest = new ProviderRequest();

            var invalidProviderRequestException =
                new InvalidProviderRequestException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.Id),
                values: "Required");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.UpdatedDate),
                values: "Required");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestException);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    invalidProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedProviderRequestValidationException))),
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
            ProviderRequest invalidProviderRequest = CreateRandomModifiedProviderRequest(invalidDate);

            var invalidProviderRequestException =
                new InvalidProviderRequestException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.UpdatedDate),
                values: "Date is not recent");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    invalidProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedProviderRequestValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfProviderRequestIsNotFoundAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);
            ProviderRequest noProviderRequest = null;

            var notFoundProviderRequestException =
                new NotFoundProviderRequestException(
                    message: $"Provider request with id {someProviderRequest.Id} was not found.");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: notFoundProviderRequestException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(noProviderRequest);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    someProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedProviderRequestValidationException))),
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
            ProviderRequest invalidProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);

            ProviderRequest storageProviderRequest =
                CreateRandomProviderRequest(randomDateTimeOffset.AddDays(-2));

            storageProviderRequest.Id = invalidProviderRequest.Id;

            var invalidProviderRequestException =
                new InvalidProviderRequestException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.TenantId),
                values: "Must not change");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.ProviderName),
                values: "Must not change");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.CreatedDate),
                values: "Must not change");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(invalidProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(storageProviderRequest);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    invalidProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(invalidProviderRequest.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedProviderRequestValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfReferenceIsTooLongAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest invalidProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);
            invalidProviderRequest.Reference = GetRandomStringWithLengthOf(256);

            var invalidProviderRequestException =
                new InvalidProviderRequestException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.Reference),
                values: "Must be 255 characters or fewer");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestException);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    invalidProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedProviderRequestValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfAlreadySentAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest invalidProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);
            ProviderRequest storageProviderRequest = CreateStorageProviderRequest(invalidProviderRequest);
            storageProviderRequest.Reference = GetRandomString();

            var invalidProviderRequestException =
                new InvalidProviderRequestException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.Reference),
                values: "Already sent");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(invalidProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(storageProviderRequest);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    invalidProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(invalidProviderRequest.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedProviderRequestValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
