// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningProviders.Exceptions;
using Signaryx.DocuSeal.Models.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfSigningRequestIsInvalidAsync()
        {
            // given
            SigningRequest requestWithoutSigners = CreateSigningRequest();
            SigningRequest requestWithoutFields = CreateSigningRequest(signingOrders: 1);
            requestWithoutFields.Signers[0].Fields = [];

            var expectedNullException = CreateValidationException(
                new InvalidDocuSealRequestException(
                    message: "Signing request and document are required."));

            var expectedSignersException = CreateValidationException(
                new InvalidDocuSealRequestException(
                    message: "Signers are required, and each needs a place to sign."));

            // when
            var actualNullException = await Assert.ThrowsAsync<SigningProviderValidationException>(
                () => SendAsync(signingRequest: null));

            var actualSignersException = await Assert.ThrowsAsync<SigningProviderValidationException>(
                () => SendAsync(requestWithoutSigners));

            var actualFieldsException = await Assert.ThrowsAsync<SigningProviderValidationException>(
                () => SendAsync(requestWithoutFields));

            // then
            actualNullException.SameExceptionAs(expectedNullException).Should().BeTrue();
            actualSignersException.SameExceptionAs(expectedSignersException).Should().BeTrue();
            actualFieldsException.SameExceptionAs(expectedSignersException).Should().BeTrue();
        }

        // DocuSeal accepts any file, and asks the signers to sign whatever it makes of it.
        [Theory]
        [InlineData("")]
        [InlineData("This is not a PDF.")]
        public async Task ShouldThrowValidationExceptionOnSendIfDocumentIsNotPdfAsync(string content)
        {
            // given
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: 1);

            var expectedException = CreateValidationException(
                new InvalidDocuSealRequestException(
                    message: "Document must be a PDF."));

            // when
            var actualException = await Assert.ThrowsAsync<SigningProviderValidationException>(
                () => SendAsync(signingRequest, Encoding.UTF8.GetBytes(content)));

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.docuSealServerBroker.CountSubmissions(signingRequest.SigningSessionId)
                .Should().Be(0);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.UnprocessableEntity)]
        public async Task ShouldThrowValidationExceptionOnSendIfDocuSealRefusesRequestAsync(
            HttpStatusCode statusCode)
        {
            // given
            string longError = "email is invalid" + new string('.', count: 1000);
            string expectedError = longError[..300];
            this.docuSealServerBroker.NextFailure = (statusCode, longError);

            var expectedException = CreateValidationException(
                new InvalidDocuSealRequestException(
                    message: $"DocuSeal refused the request: {expectedError}"));

            // when
            var actualException = await Assert.ThrowsAsync<SigningProviderValidationException>(
                () => SendAsync(CreateSigningRequest(signingOrders: 1)));

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
        }
    }
}
