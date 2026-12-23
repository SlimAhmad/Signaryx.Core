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

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.ProviderRequests
{
    public partial class ProviderRequestOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningPageAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ProviderRequest retrievedProviderRequest =
                CreateProviderRequest(GetRandomDateTimeOffset(), reference: GetRandomString());

            string providerName = retrievedProviderRequest.ProviderName;
            Guid inputSigningSessionId = retrievedProviderRequest.Id;
            Guid inputParticipantId = Guid.NewGuid();
            var signingPage = new Uri("https://example.com/s/some-page");
            Uri expectedSigningPage = signingPage;

            var sequence = new MockSequence();

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderRequestByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedProviderRequest);

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ReturnsAsync(providerName);

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningPageAsync(
                    retrievedProviderRequest.TenantId,
                    retrievedProviderRequest.Reference,
                    inputParticipantId,
                    randomCancellationToken))
                    .ReturnsAsync(signingPage);

            // when
            Uri actualSigningPage =
                await this.providerRequestOrchestrationService.RetrieveSigningPageAsync(
                    inputSigningSessionId, inputParticipantId, randomCancellationToken);

            // then
            actualSigningPage.Should().BeSameAs(expectedSigningPage);

            this.providerRequestServiceMock.Verify(service =>
                service.RetrieveProviderRequestByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingRequestServiceMock.Verify(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken),
                    Times.Once);

            this.signingRequestServiceMock.Verify(service =>
                service.RetrieveSigningPageAsync(
                    retrievedProviderRequest.TenantId,
                    retrievedProviderRequest.Reference,
                    inputParticipantId,
                    randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
