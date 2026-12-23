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

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningReportAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            string inputReference = GetRandomString();
            var returnedSigningReport = new SigningReport { Signers = [new SignerReport()] };
            SigningReport expectedSigningReport = returnedSigningReport.DeepClone();

            this.signingProviderBrokerMock.Setup(broker =>
                broker.RetrieveSigningReportAsync(
                    inputTenantId, inputReference, randomCancellationToken))
                    .ReturnsAsync(returnedSigningReport);

            // when
            SigningReport actualSigningReport =
                await this.signingRequestService.RetrieveSigningReportAsync(
                    inputTenantId, inputReference, randomCancellationToken);

            // then
            actualSigningReport.Should().BeEquivalentTo(expectedSigningReport);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.RetrieveSigningReportAsync(
                    inputTenantId, inputReference, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
