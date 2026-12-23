// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Avalonia.Models.Services.Foundations.Signings;
using Signaryx.Avalonia.Models.Services.Foundations.Signings.Exceptions;
using Xeptions;

namespace Signaryx.Avalonia.Tests.Unit.Services.Foundations.Signings
{
    public partial class SigningServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionIfInputIsMissingAndLogItAsync(string missingText)
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.signingService.ConfirmSigningCodeAsync(missingText, TestToken).AsTask(),
                CreateInvalidException("code", "Text is required"));

            await AssertValidationExceptionAsync(
                () => this.signingService.DeclineDocumentAsync(missingText, TestToken).AsTask(),
                CreateInvalidException("reason", "Text is required"));

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0)]
        [InlineData((1024 * 1024) + 1)]
        public async Task ShouldThrowValidationExceptionOnSignIfImageIsInvalidAndLogItAsync(int? length)
        {
            // given
            byte[] invalidImage = length is null ? null : new byte[length.Value];

            // when . then
            await AssertValidationExceptionAsync(
                () => this.signingService.SignDocumentAsync(invalidImage, TestToken).AsTask(),
                CreateInvalidException("image", "Image of at most 1 MB is required"));

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("/s/some-page")]
        [InlineData("http://example.com/s/some-page")]
        [InlineData("file:///etc/passwd")]
        [InlineData("javascript:alert(1)")]
        public async Task ShouldThrowValidationExceptionOnRetrievePageIfAddressIsUnsafeAndLogItAsync(string address)
        {
            // given
            var signingPageAddress = new SigningPageAddress();
            signingPageAddress.Address = address is null ? null : new Uri(address, UriKind.RelativeOrAbsolute);

            this.signingApiBrokerMock.Setup(broker =>
                broker.GetSigningPageAsync(TestToken))
                    .ReturnsAsync(signingPageAddress);

            // when . then
            await AssertValidationExceptionAsync(
                () => this.signingService.RetrieveSigningPageAsync(TestToken).AsTask(),
                CreateInvalidException("Address", "Address must start with https"));
        }

        [Fact]
        public async Task ShouldAcceptPageAddressOnThisDeviceAsync()
        {
            // given
            var signingPageAddress = new SigningPageAddress();
            signingPageAddress.Address = new Uri("http://localhost:5000/s/some-page");

            this.signingApiBrokerMock.Setup(broker =>
                broker.GetSigningPageAsync(TestToken))
                    .ReturnsAsync(signingPageAddress);

            // when
            Uri actualAddress = await this.signingService.RetrieveSigningPageAsync(TestToken);

            // then
            actualAddress.Should().BeSameAs(signingPageAddress.Address);
        }

        private async Task AssertValidationExceptionAsync(Func<Task> action, Xeption expectedInnerException)
        {
            var expectedException =
                new SigningValidationException(
                    message: "Signing validation error occurred, fix the errors and try again.",
                    innerException: expectedInnerException);

            var actualException = await Assert.ThrowsAsync<SigningValidationException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);
        }

        private static InvalidSigningException CreateInvalidException(string parameter, string error)
        {
            var invalidSigningException =
                new InvalidSigningException(
                    message: "Signing is invalid, fix the errors and try again.");

            invalidSigningException.AddData(key: parameter, values: error);

            return invalidSigningException;
        }
    }
}
