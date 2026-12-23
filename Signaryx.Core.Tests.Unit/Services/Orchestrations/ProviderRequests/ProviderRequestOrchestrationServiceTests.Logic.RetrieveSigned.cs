// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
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
        public async Task ShouldRetrieveSignedDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ProviderRequest retrievedProviderRequest =
                CreateProviderRequest(GetRandomDateTimeOffset(), reference: GetRandomString());

            string providerName = retrievedProviderRequest.ProviderName;
            Guid inputSigningSessionId = retrievedProviderRequest.Id;
            var signedContent = new MemoryStream();
            Stream expectedContent = signedContent;

            var sequence = new MockSequence();

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderRequestByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedProviderRequest);

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ReturnsAsync(providerName);

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignedDocumentAsync(
                    retrievedProviderRequest.TenantId, retrievedProviderRequest.Reference, randomCancellationToken))
                    .ReturnsAsync(signedContent);

            // when
            Stream actualContent =
                await this.providerRequestOrchestrationService.RetrieveSignedDocumentAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);

            this.providerRequestServiceMock.Verify(service =>
                service.RetrieveProviderRequestByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingRequestServiceMock.Verify(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken),
                    Times.Once);

            this.signingRequestServiceMock.Verify(service =>
                service.RetrieveSignedDocumentAsync(
                    retrievedProviderRequest.TenantId, retrievedProviderRequest.Reference, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
