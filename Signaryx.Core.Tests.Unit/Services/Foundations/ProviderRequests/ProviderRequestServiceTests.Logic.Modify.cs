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
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.ProviderRequests
{
    public partial class ProviderRequestServiceTests
    {
        [Fact]
        public async Task ShouldModifyProviderRequestAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest randomProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);
            ProviderRequest inputProviderRequest = randomProviderRequest;
            ProviderRequest storageProviderRequest = CreateStorageProviderRequest(inputProviderRequest);
            ProviderRequest updatedProviderRequest = inputProviderRequest.DeepClone();
            ProviderRequest expectedProviderRequest = updatedProviderRequest.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(inputProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(storageProviderRequest);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateProviderRequestAsync(
                    inputProviderRequest, storageProviderRequest, randomCancellationToken))
                    .ReturnsAsync(updatedProviderRequest);

            // when
            ProviderRequest actualProviderRequest =
                await this.providerRequestService.ModifyProviderRequestAsync(
                    inputProviderRequest, randomCancellationToken);

            // then
            actualProviderRequest.Should().BeEquivalentTo(expectedProviderRequest);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(
                    inputProviderRequest, storageProviderRequest, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
