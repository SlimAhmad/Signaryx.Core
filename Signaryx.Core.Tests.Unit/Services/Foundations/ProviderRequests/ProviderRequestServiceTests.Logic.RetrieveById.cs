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
        public async Task ShouldRetrieveProviderRequestByIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest randomProviderRequest = CreateRandomProviderRequest(randomDateTimeOffset);
            Guid inputProviderRequestId = randomProviderRequest.Id;
            ProviderRequest selectedProviderRequest = randomProviderRequest;
            ProviderRequest expectedProviderRequest = selectedProviderRequest.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(inputProviderRequestId, randomCancellationToken))
                    .ReturnsAsync(selectedProviderRequest);

            // when
            ProviderRequest actualProviderRequest =
                await this.providerRequestService.RetrieveProviderRequestByIdAsync(
                    inputProviderRequestId, randomCancellationToken);

            // then
            actualProviderRequest.Should().BeEquivalentTo(expectedProviderRequest);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(inputProviderRequestId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
