// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.DocuSeal;
using Signaryx.DocuSeal.Models.Accounts;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningPageAsync()
        {
            // given
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: [1, 2]);
            string reference = await SendAsync(signingRequest);
            var serverAddress = new Uri(this.docuSealServerBroker.Account.ApiAddress);
            var expectedSigningPage = new Uri(serverAddress, $"/s/slug{reference}x1");

            // when
            Uri actualSigningPage = await this.signingProvider.RetrieveSigningPageAsync(
                signingRequest.TenantId, reference, signingRequest.Signers[1].ParticipantId, TestToken);

            // then
            actualSigningPage.Should().Be(expectedSigningPage);
        }

        [Theory]
        [InlineData("https://api.docuseal.com", null, "https://docuseal.com/s/abc")]
        [InlineData("https://api.docuseal.eu/", null, "https://docuseal.eu/s/abc")]
        [InlineData("https://sign.example.com/api", null, "https://sign.example.com/s/abc")]
        [InlineData("https://example.com/docuseal/api/", null, "https://example.com/docuseal/s/abc")]
        [InlineData("https://api.docuseal.com", "https://sign.example.com/", "https://sign.example.com/s/abc")]
        public void ShouldFindSigningPageOfAccount(
            string apiAddress,
            string signingAddress,
            string expectedSigningPage)
        {
            // given
            var account = new DocuSealAccount
            {
                ApiKey = "key",
                ApiAddress = apiAddress,
                SigningAddress = signingAddress
            };

            // when
            Uri actualSigningPage = DocuSealProvider.CreateSigningPage(account, slug: "abc");

            // then
            actualSigningPage.Should().Be(new Uri(expectedSigningPage));
        }
    }
}
