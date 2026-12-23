// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests
    {
        [Fact]
        public async Task ShouldRetrieveSignedDocumentAsync()
        {
            // given
            byte[] expectedContent = CreateRandomContent();
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: 1);
            string reference = await SendAsync(signingRequest, expectedContent);
            this.docuSealServerBroker.SignAs(reference, signingRequest.Signers[0].ParticipantId);

            // when
            using Stream signedDocument = await this.signingProvider.RetrieveSignedDocumentAsync(
                signingRequest.TenantId, reference, TestToken);

            // then
            using var actualContent = new MemoryStream();
            await signedDocument.CopyToAsync(actualContent, TestToken);
            actualContent.ToArray().Should().Equal(expectedContent);
            signedDocument.CanSeek.Should().BeTrue();
            this.docuSealServerBroker.WasKeySentWithDownload.Should().BeFalse();
        }
    }
}
