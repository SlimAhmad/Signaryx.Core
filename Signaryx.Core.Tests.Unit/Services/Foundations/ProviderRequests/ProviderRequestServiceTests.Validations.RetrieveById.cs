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
        public async Task ShouldThrowValidationExceptionOnRetrieveByIdIfIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidProviderRequestId = Guid.Empty;

            var invalidProviderRequestException =
                new InvalidProviderRequestException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestException.AddData(
                key: nameof(ProviderRequest.Id),
                values: "Required");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestException);

            // when
            ValueTask<ProviderRequest> retrieveProviderRequestByIdTask =
                this.providerRequestService.RetrieveProviderRequestByIdAsync(
                    invalidProviderRequestId, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    retrieveProviderRequestByIdTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnRetrieveByIdIfProviderRequestIsNotFoundAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someProviderRequestId = Guid.NewGuid();
            ProviderRequest noProviderRequest = null;

            var notFoundProviderRequestException =
                new NotFoundProviderRequestException(
                    message: $"Provider request with id {someProviderRequestId} was not found.");

            var expectedProviderRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: notFoundProviderRequestException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequestId, randomCancellationToken))
                    .ReturnsAsync(noProviderRequest);

            // when
            ValueTask<ProviderRequest> retrieveProviderRequestByIdTask =
                this.providerRequestService.RetrieveProviderRequestByIdAsync(
                    someProviderRequestId, randomCancellationToken);

            ProviderRequestValidationException actualProviderRequestValidationException =
                await Assert.ThrowsAsync<ProviderRequestValidationException>(
                    retrieveProviderRequestByIdTask.AsTask);

            // then
            actualProviderRequestValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequestId, randomCancellationToken),
                    Times.Once);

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
