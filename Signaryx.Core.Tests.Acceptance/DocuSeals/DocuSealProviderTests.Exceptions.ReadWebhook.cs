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
        public async Task ShouldThrowDependencyExceptionOnReadIfThereIsNoWebhookSecretAsync()
        {
            // given
            DocuSealAccount account = this.docuSealServerBroker.Account;
            account.WebhookSecret = null;
            var provider = new DocuSealProvider(account);
            SigningWebhook signingWebhook = this.docuSealServerBroker.SignWebhook(body: "{}");

            var expectedException = CreateDependencyException(
                new InvalidDocuSealAccountException(
                    message: "DocuSeal webhook secret is required."));

            // when
            Func<Task> action = async () =>
                await provider.ReadSigningWebhookAsync(Guid.NewGuid(), signingWebhook, TestToken);

            // then
            var actualException = await Assert.ThrowsAsync<SigningProviderDependencyException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
        }
    }
}
