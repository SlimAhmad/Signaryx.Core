// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Avalonia.Models.Services.Foundations.Signings;

namespace Signaryx.Avalonia.Tests.Unit.Services.Foundations.Signings
{
    public partial class SigningServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningAsync()
        {
            // given
            var expectedResult = new Signing();

            this.signingApiBrokerMock.Setup(broker =>
                broker.GetSigningAsync(TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            Signing actualResult =
                await this.signingService.RetrieveSigningAsync(TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signingApiBrokerMock.Verify(broker =>
                broker.GetSigningAsync(TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSigningDocumentAsync()
        {
            // given
            byte[] expectedResult = Guid.NewGuid().ToByteArray();

            this.signingApiBrokerMock.Setup(broker =>
                broker.GetSigningDocumentAsync(TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            byte[] actualResult =
                await this.signingService.RetrieveSigningDocumentAsync(TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signingApiBrokerMock.Verify(broker =>
                broker.GetSigningDocumentAsync(TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSigningPageAsync()
        {
            // given
            var signingPageAddress = new SigningPageAddress();
            signingPageAddress.Address = new Uri("https://example.com/s/some-page");

            this.signingApiBrokerMock.Setup(broker =>
                broker.GetSigningPageAsync(TestToken))
                    .ReturnsAsync(signingPageAddress);

            // when
            Uri actualResult =
                await this.signingService.RetrieveSigningPageAsync(TestToken);

            // then
            actualResult.Should().BeSameAs(signingPageAddress.Address);

            this.signingApiBrokerMock.Verify(broker =>
                broker.GetSigningPageAsync(TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddSigningCodeAsync()
        {
            // given
            var signingCodeDelivery = new SigningCodeDelivery();
            signingCodeDelivery.ExpirationDate = DateTimeOffset.UtcNow;

            this.signingApiBrokerMock.Setup(broker =>
                broker.PostSigningCodeAsync(TestToken))
                    .ReturnsAsync(signingCodeDelivery);

            // when
            DateTimeOffset actualResult =
                await this.signingService.AddSigningCodeAsync(TestToken);

            // then
            actualResult.Should().Be(signingCodeDelivery.ExpirationDate);

            this.signingApiBrokerMock.Verify(broker =>
                broker.PostSigningCodeAsync(TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldConfirmSigningCodeAsync()
        {
            // given
            string code = CreateRandomString();
            var expectedResult = new Signing();

            this.signingApiBrokerMock.Setup(broker =>
                broker.PostConfirmationAsync(
                    It.Is<SigningCodeForm>(form => form.Code == code), TestToken))
                            .ReturnsAsync(expectedResult);

            // when
            Signing actualResult =
                await this.signingService.ConfirmSigningCodeAsync(code, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signingApiBrokerMock.Verify(broker =>
                broker.PostConfirmationAsync(
                    It.Is<SigningCodeForm>(form => form.Code == code), TestToken),
                            Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSignDocumentAsync()
        {
            // given
            byte[] image = Guid.NewGuid().ToByteArray();
            var expectedResult = new Signing();

            this.signingApiBrokerMock.Setup(broker =>
                broker.PostSignatureAsync(
                    It.Is<SignatureForm>(form => form.Image == image), TestToken))
                            .ReturnsAsync(expectedResult);

            // when
            Signing actualResult =
                await this.signingService.SignDocumentAsync(image, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signingApiBrokerMock.Verify(broker =>
                broker.PostSignatureAsync(
                    It.Is<SignatureForm>(form => form.Image == image), TestToken),
                            Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldDeclineDocumentAsync()
        {
            // given
            string reason = CreateRandomString();
            var expectedResult = new Signing();

            this.signingApiBrokerMock.Setup(broker =>
                broker.PostDeclineAsync(
                    It.Is<DeclineForm>(form => form.Reason == reason), TestToken))
                            .ReturnsAsync(expectedResult);

            // when
            Signing actualResult =
                await this.signingService.DeclineDocumentAsync(reason, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signingApiBrokerMock.Verify(broker =>
                broker.PostDeclineAsync(
                    It.Is<DeclineForm>(form => form.Reason == reason), TestToken),
                            Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
