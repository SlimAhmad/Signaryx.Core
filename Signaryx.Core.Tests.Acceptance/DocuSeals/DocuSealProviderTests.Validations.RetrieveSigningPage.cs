// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningProviders.Exceptions;
using Signaryx.DocuSeal;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.DocuSeal.Models.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveSigningPageIfSignerIsUnknownAsync()
        {
            // given
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: 1);
            string reference = await SendAsync(signingRequest);

            var expectedException = CreateValidationException(
                new InvalidDocuSealRequestException(
                    message: "This person is not a signer of the submission."));

            // when
            Func<Task> action = async () =>
                await this.signingProvider.RetrieveSigningPageAsync(
                    signingRequest.TenantId, reference, participantId: Guid.NewGuid(), TestToken);

            // then
            var actualException = await Assert.ThrowsAsync<SigningProviderValidationException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("../users")]
        [InlineData("a?b")]
        public async Task ShouldThrowDependencyExceptionOnRetrieveSigningPageIfSlugIsInvalidAsync(string invalidSlug)
        {
            // given
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: 1);
            string reference = await SendAsync(signingRequest);
            Guid participantId = signingRequest.Signers[0].ParticipantId;
            this.docuSealServerBroker.SetSlug(reference, participantId, invalidSlug);

            var expectedException = CreateDependencyException(
                new FailedDocuSealException(message: "DocuSeal did not return a signing page."));

            // when
            Func<Task> action = async () =>
                await this.signingProvider.RetrieveSigningPageAsync(
                    signingRequest.TenantId, reference, participantId, TestToken);

            // then
            var actualException = await Assert.ThrowsAsync<SigningProviderDependencyException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
        }

        [Theory]
        [InlineData("")]
        [InlineData("sign.example.com")]
        [InlineData("http://sign.example.com")]
        public void ShouldThrowExceptionIfSigningAddressIsInvalid(string invalidSigningAddress)
        {
            // given
            var account = new DocuSealAccount
            {
                ApiKey = "key",
                SigningAddress = invalidSigningAddress
            };

            // when
            Action action = () => _ = new DocuSealProvider(account);

            // then
            action.Should().Throw<InvalidDocuSealAccountException>()
                .WithMessage("DocuSeal signing address must start with https.");
        }
    }
}
