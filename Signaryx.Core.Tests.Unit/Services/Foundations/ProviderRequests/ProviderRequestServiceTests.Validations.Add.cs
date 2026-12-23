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
        public async Task ShouldThrowValidationExceptionOnAddIfProviderRequestIsNullAndLogItAsync()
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
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    nullProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    addProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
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
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnAddIfProviderRequestIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidProviderRequest = new ProviderRequest();
            invalidProviderRequest.ProviderName = invalidText;

            var invalidProviderRequestException =
                new InvalidProviderRequestException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.Id),
                values: "Required");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.TenantId),
                values: "Required");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.ProviderName),
                values: "Required");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.CreatedDate),
                values: "Required");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestException);

            // when
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    invalidProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    addProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfProviderNameIsTooLongAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ProviderRequest invalidProviderRequest = CreateRandomProviderRequest(GetRandomDateTimeOffset());
            invalidProviderRequest.ProviderName = GetRandomStringWithLengthOf(101);

            var invalidProviderRequestException =
                new InvalidProviderRequestException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.ProviderName),
                values: "Must be 100 characters or fewer");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestException);

            // when
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    invalidProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    addProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfAlreadySentAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ProviderRequest invalidProviderRequest = CreateRandomProviderRequest(GetRandomDateTimeOffset());
            invalidProviderRequest.Reference = GetRandomString();

            var invalidProviderRequestException =
                new InvalidProviderRequestException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.Reference),
                values: "Must be empty when added");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestException);

            // when
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    invalidProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    addProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfUpdatedDateIsNotSameAsCreatedDateAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ProviderRequest invalidProviderRequest = CreateRandomProviderRequest(GetRandomDateTimeOffset());
            invalidProviderRequest.UpdatedDate = invalidProviderRequest.CreatedDate.AddDays(1);

            var invalidProviderRequestException =
                new InvalidProviderRequestException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.UpdatedDate),
                values: "Must be the same as CreatedDate");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestException);

            // when
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    invalidProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    addProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfCreatedDateIsNotRecentAndLogItAsync(int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            ProviderRequest invalidProviderRequest = CreateRandomProviderRequest(invalidDate);

            var invalidProviderRequestException =
                new InvalidProviderRequestException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.CreatedDate),
                values: "Date is not recent");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    invalidProviderRequest, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    addProviderRequestTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(
                    It.IsAny<ProviderRequest>(), It.IsAny<CancellationToken>()),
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
