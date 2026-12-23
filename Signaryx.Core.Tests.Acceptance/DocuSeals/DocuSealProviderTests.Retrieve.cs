// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningReportAsync()
        {
            // given
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: [1, 2, 3]);
            string reference = await SendAsync(signingRequest);
            this.docuSealServerBroker.SignAs(reference, signingRequest.Signers[0].ParticipantId);
            this.docuSealServerBroker.DeclineAs(reference, signingRequest.Signers[1].ParticipantId);

            // when
            SigningReport signingReport = await this.signingProvider.RetrieveSigningReportAsync(
                signingRequest.TenantId, reference, TestToken);

            // then
            signingReport.Status.Should().Be(SigningReportStatus.Declined);

            signingReport.Signers.Select(signer => signer.ParticipantId)
                .Should().Equal(signingRequest.Signers.Select(signer => signer.ParticipantId));

            signingReport.Signers[0].SignedDate.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1));
            signingReport.Signers[0].DeclinedDate.Should().BeNull();
            signingReport.Signers[1].SignedDate.Should().BeNull();

            signingReport.Signers[1].DeclinedDate.Should()
                .BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1));

            signingReport.Signers[2].SignedDate.Should().BeNull();
            signingReport.Signers[2].DeclinedDate.Should().BeNull();
        }

        [Theory]
        [InlineData("pending", SigningReportStatus.InProgress)]
        [InlineData("completed", SigningReportStatus.Completed)]
        [InlineData("declined", SigningReportStatus.Declined)]
        [InlineData("expired", SigningReportStatus.Expired)]
        public async Task ShouldRetrieveStatusOfSigningRequestAsync(
            string status,
            SigningReportStatus expectedStatus)
        {
            // given
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: 1);
            string reference = await SendAsync(signingRequest);
            this.docuSealServerBroker.SetStatus(reference, status);

            // when
            SigningReport signingReport = await this.signingProvider.RetrieveSigningReportAsync(
                signingRequest.TenantId, reference, TestToken);

            // then
            signingReport.Status.Should().Be(expectedStatus);
        }
    }
}
