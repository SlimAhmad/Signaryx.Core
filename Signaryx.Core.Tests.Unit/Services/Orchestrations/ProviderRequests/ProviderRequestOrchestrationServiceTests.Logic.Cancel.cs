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
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.ProviderRequests
{
    public partial class ProviderRequestOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldCancelSigningRequestAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ProviderRequest retrievedProviderRequest =
                CreateProviderRequest(GetRandomDateTimeOffset(), reference: GetRandomString());

            string providerName = retrievedProviderRequest.ProviderName;
            Guid inputSigningSessionId = retrievedProviderRequest.Id;
            ProviderRequest expectedProviderRequest = retrievedProviderRequest.DeepClone();

            var sequence = new MockSequence();

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderRequestByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedProviderRequest);

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ReturnsAsync(providerName);

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.CancelSigningRequestAsync(
                    retrievedProviderRequest.TenantId, retrievedProviderRequest.Reference, randomCancellationToken))
                    .ReturnsAsync(retrievedProviderRequest.Reference);

            // when
            ProviderRequest actualProviderRequest =
                await this.providerRequestOrchestrationService.CancelSigningRequestAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualProviderRequest.Should().BeEquivalentTo(expectedProviderRequest);

            this.providerRequestServiceMock.Verify(service =>
                service.RetrieveProviderRequestByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingRequestServiceMock.Verify(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken),
                    Times.Once);

            this.signingRequestServiceMock.Verify(service =>
                service.CancelSigningRequestAsync(
                    retrievedProviderRequest.TenantId, retrievedProviderRequest.Reference, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotCancelSigningRequestIfNothingWasSentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();

            var providerRequestValidationException =
                new ProviderRequestValidationException(
                    message: GetRandomString(),
                    innerException: new NotFoundProviderRequestException(message: GetRandomString()));

            this.providerRequestServiceMock.Setup(service =>
                service.RetrieveProviderRequestByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(providerRequestValidationException);

            // when
            ProviderRequest actualProviderRequest =
                await this.providerRequestOrchestrationService.CancelSigningRequestAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualProviderRequest.Should().BeNull();

            this.providerRequestServiceMock.Verify(service =>
                service.RetrieveProviderRequestByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
