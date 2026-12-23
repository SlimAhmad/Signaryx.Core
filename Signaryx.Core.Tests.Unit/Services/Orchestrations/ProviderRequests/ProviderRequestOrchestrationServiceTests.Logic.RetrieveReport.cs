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
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.ProviderRequests
{
    public partial class ProviderRequestOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningReportAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ProviderRequest retrievedProviderRequest =
                CreateProviderRequest(GetRandomDateTimeOffset(), reference: GetRandomString());

            string providerName = retrievedProviderRequest.ProviderName;
            Guid inputSigningSessionId = retrievedProviderRequest.Id;
            var returnedSigningReport = new SigningReport();
            SigningReport expectedSigningReport = returnedSigningReport.DeepClone();

            var sequence = new MockSequence();

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderRequestByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedProviderRequest);

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ReturnsAsync(providerName);

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningReportAsync(
                    retrievedProviderRequest.TenantId, retrievedProviderRequest.Reference, randomCancellationToken))
                    .ReturnsAsync(returnedSigningReport);

            // when
            SigningReport actualSigningReport =
                await this.providerRequestOrchestrationService.RetrieveSigningReportAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualSigningReport.Should().BeEquivalentTo(expectedSigningReport);

            this.providerRequestServiceMock.Verify(service =>
                service.RetrieveProviderRequestByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingRequestServiceMock.Verify(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken),
                    Times.Once);

            this.signingRequestServiceMock.Verify(service =>
                service.RetrieveSigningReportAsync(
                    retrievedProviderRequest.TenantId, retrievedProviderRequest.Reference, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
