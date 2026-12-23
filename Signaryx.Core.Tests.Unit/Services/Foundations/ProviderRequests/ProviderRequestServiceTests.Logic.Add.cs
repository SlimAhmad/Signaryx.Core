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
        public async Task ShouldAddProviderRequestAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest randomProviderRequest = CreateRandomProviderRequest(randomDateTimeOffset);
            ProviderRequest inputProviderRequest = randomProviderRequest;
            ProviderRequest insertedProviderRequest = inputProviderRequest.DeepClone();
            ProviderRequest expectedProviderRequest = insertedProviderRequest.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertProviderRequestAsync(inputProviderRequest, randomCancellationToken))
                    .ReturnsAsync(insertedProviderRequest);

            // when
            ProviderRequest actualProviderRequest =
                await this.providerRequestService.AddProviderRequestAsync(
                    inputProviderRequest, randomCancellationToken);

            // then
            actualProviderRequest.Should().BeEquivalentTo(expectedProviderRequest);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(inputProviderRequest, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
