// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests
    {
        [Fact]
        public async Task ShouldCancelSigningRequestAsync()
        {
            // given
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: 1);
            string reference = await SendAsync(signingRequest);

            // when
            await this.signingProvider.CancelSigningRequestAsync(
                signingRequest.TenantId, reference, TestToken);

            // then
            SigningReport signingReport = await this.signingProvider.RetrieveSigningReportAsync(
                signingRequest.TenantId, reference, TestToken);

            signingReport.Status.Should().Be(SigningReportStatus.Cancelled);
        }

        [Fact]
        public async Task ShouldDoNothingOnRepeatedCancelAsync()
        {
            // given
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: 1);
            string reference = await SendAsync(signingRequest);

            await this.signingProvider.CancelSigningRequestAsync(
                signingRequest.TenantId, reference, TestToken);

            string expectedArchiveDate = this.docuSealServerBroker.RetrieveArchiveDate(reference);

            // when
            await this.signingProvider.CancelSigningRequestAsync(
                signingRequest.TenantId, reference, TestToken);

            // then
            this.docuSealServerBroker.RetrieveArchiveDate(reference).Should().Be(expectedArchiveDate);
        }
    }
}
