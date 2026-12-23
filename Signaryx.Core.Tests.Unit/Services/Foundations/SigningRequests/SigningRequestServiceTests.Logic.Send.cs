// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        [Fact]
        public async Task ShouldSendSigningRequestAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningRequest inputSigningRequest = CreateRandomSigningRequest();
            var inputContent = new MemoryStream();
            string returnedReference = GetRandomString();
            string expectedReference = returnedReference;

            this.signingProviderBrokerMock.Setup(broker =>
                broker.SendSigningRequestAsync(
                    inputSigningRequest, inputContent, randomCancellationToken))
                    .ReturnsAsync(returnedReference);

            // when
            string actualReference =
                await this.signingRequestService.SendSigningRequestAsync(
                    inputSigningRequest, inputContent, randomCancellationToken);

            // then
            actualReference.Should().Be(expectedReference);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.SendSigningRequestAsync(
                    inputSigningRequest, inputContent, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
