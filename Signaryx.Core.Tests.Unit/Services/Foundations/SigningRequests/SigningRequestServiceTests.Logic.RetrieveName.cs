// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveProviderNameAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string providerName = GetRandomString();
            string expectedProviderName = providerName;

            this.signingProviderBrokerMock.Setup(broker =>
                broker.GetProviderNameAsync(randomCancellationToken))
                    .ReturnsAsync(providerName);

            // when
            string actualProviderName =
                await this.signingRequestService.RetrieveProviderNameAsync(randomCancellationToken);

            // then
            actualProviderName.Should().Be(expectedProviderName);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.GetProviderNameAsync(randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
