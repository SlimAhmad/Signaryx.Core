// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.ProviderRequests
{
    public partial class ProviderRequestServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnModifyIfConcurrencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);
            ProviderRequest storageProviderRequest = CreateStorageProviderRequest(someProviderRequest);
            var dbUpdateConcurrencyException = new DbUpdateConcurrencyException();
            dbUpdateConcurrencyException.Data.Add("ErrorCode", new List<string> { "DbUpdateConcurrencyException" });

            var lockedProviderRequestException =
                new LockedProviderRequestException(
                    message: "Provider request was changed by another request, try again.",
                    innerException: dbUpdateConcurrencyException,
                    data: dbUpdateConcurrencyException.Data);

            var expectedProviderRequestDependencyValidationException =
                new ProviderRequestDependencyValidationException(
                    message: "Provider request dependency validation error occurred, fix the errors and try again.",
                    innerException: lockedProviderRequestException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(storageProviderRequest);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateProviderRequestAsync(someProviderRequest, storageProviderRequest, randomCancellationToken))
                    .ThrowsAsync(dbUpdateConcurrencyException);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    someProviderRequest, randomCancellationToken);

            ProviderRequestDependencyValidationException actualProviderRequestDependencyValidationException =
                await Assert.ThrowsAsync<ProviderRequestDependencyValidationException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestDependencyValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(someProviderRequest, storageProviderRequest, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedProviderRequestDependencyValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
