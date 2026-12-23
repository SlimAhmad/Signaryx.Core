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
    }
}
