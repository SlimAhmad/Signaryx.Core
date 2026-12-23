// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningPageAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            string inputReference = GetRandomString();
            Guid inputParticipantId = Guid.NewGuid();
            var signingPage = new Uri("https://example.com/s/some-page");
            Uri expectedSigningPage = signingPage;

            this.signingProviderBrokerMock.Setup(broker =>
                broker.RetrieveSigningPageAsync(
                    inputTenantId, inputReference, inputParticipantId, randomCancellationToken))
                    .ReturnsAsync(signingPage);

            // when
            Uri actualSigningPage =
                await this.signingRequestService.RetrieveSigningPageAsync(
                    inputTenantId, inputReference, inputParticipantId, randomCancellationToken);

            // then
            actualSigningPage.Should().BeSameAs(expectedSigningPage);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.RetrieveSigningPageAsync(
                    inputTenantId, inputReference, inputParticipantId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
