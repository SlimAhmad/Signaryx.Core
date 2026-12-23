// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Foundations.SignerTokens
{
    public partial class SignerTokenServiceTests
    {
        [Fact]
        public async Task ShouldAddSignerTokenAsync()
        {
            // given
            Signer inputSigner = CreateRandomSigner();
            DateTimeOffset inputExpirationDate = DateTimeOffset.UtcNow.AddDays(7);
            string signerText = JsonSerializer.Serialize(inputSigner);
            string expectedToken = Guid.NewGuid().ToString();

            this.protectionBrokerMock.Setup(broker =>
                broker.ProtectAsync(signerText, inputExpirationDate, TestToken))
                    .ReturnsAsync(expectedToken);

            // when
            string actualToken =
                await this.signerTokenService.AddSignerTokenAsync(inputSigner, inputExpirationDate, TestToken);

            // then
            actualToken.Should().Be(expectedToken);

            this.protectionBrokerMock.Verify(broker =>
                broker.ProtectAsync(signerText, inputExpirationDate, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSignerByTokenAsync()
        {
            // given
            Signer expectedSigner = CreateRandomSigner();
            string inputToken = Guid.NewGuid().ToString();

            this.protectionBrokerMock.Setup(broker =>
                broker.UnprotectAsync(inputToken, TestToken))
                    .ReturnsAsync(JsonSerializer.Serialize(expectedSigner));

            // when
            Signer actualSigner =
                await this.signerTokenService.RetrieveSignerByTokenAsync(inputToken, TestToken);

            // then
            actualSigner.Should().BeEquivalentTo(expectedSigner);

            this.protectionBrokerMock.Verify(broker =>
                broker.UnprotectAsync(inputToken, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
