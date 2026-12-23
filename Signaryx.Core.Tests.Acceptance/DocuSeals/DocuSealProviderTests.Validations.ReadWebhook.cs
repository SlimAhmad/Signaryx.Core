// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
        public async Task ShouldThrowValidationExceptionOnReadIfWebhookIsNotFromDocuSealAsync()
        {
            // given
            string body = """{"event_type":"form.completed","data":{"id":1}}""";
            SigningWebhook changedWebhook = this.docuSealServerBroker.SignWebhook(body);
            changedWebhook.Body = body.Replace("1", "2");
            SigningWebhook unsignedWebhook = this.docuSealServerBroker.SignWebhook(body);
            unsignedWebhook.Headers.Clear();

            SigningWebhook oldWebhook = this.docuSealServerBroker.SignWebhook(
                body, sentDate: DateTimeOffset.UtcNow.AddMinutes(-6));

            var expectedSignatureException = CreateValidationException(
                new InvalidDocuSealWebhookException(message: "Webhook signature is not valid."));

            var expectedAgeException = CreateValidationException(
                new InvalidDocuSealWebhookException(message: "Webhook is too old."));

            // when
            SigningProviderValidationException changedException = await CatchReadExceptionAsync(changedWebhook);
            SigningProviderValidationException unsignedException = await CatchReadExceptionAsync(unsignedWebhook);
            SigningProviderValidationException oldException = await CatchReadExceptionAsync(oldWebhook);

            // then
            changedException.SameExceptionAs(expectedSignatureException).Should().BeTrue();
            unsignedException.SameExceptionAs(expectedSignatureException).Should().BeTrue();
            oldException.SameExceptionAs(expectedAgeException).Should().BeTrue();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnReadIfWebhookIsNullAsync()
        {
            // given
            var expectedException = CreateValidationException(
                new InvalidDocuSealWebhookException(message: "Webhook body and headers are required."));

            // when
            SigningProviderValidationException nullException =
                await CatchReadExceptionAsync(signingWebhook: null);

            SigningProviderValidationException emptyException =
                await CatchReadExceptionAsync(new SigningWebhook());

            // then
            nullException.SameExceptionAs(expectedException).Should().BeTrue();
            emptyException.SameExceptionAs(expectedException).Should().BeTrue();
        }

        private async Task<SigningProviderValidationException> CatchReadExceptionAsync(
            SigningWebhook signingWebhook)
        {
            return await Assert.ThrowsAsync<SigningProviderValidationException>(
                () => this.signingProvider.ReadSigningWebhookAsync(
                    Guid.NewGuid(), signingWebhook, TestToken).AsTask());
        }
    }
}
