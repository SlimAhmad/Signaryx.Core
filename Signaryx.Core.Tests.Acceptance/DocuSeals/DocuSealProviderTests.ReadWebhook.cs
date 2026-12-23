// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests
    {
        [Fact]
        public async Task ShouldReadSigningWebhookAsync()
        {
            // given
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: 1);
            string reference = await SendAsync(signingRequest);

            SigningWebhook formWebhook = this.docuSealServerBroker.CreateFormWebhook(
                reference, signingRequest.Signers[0].ParticipantId);

            SigningWebhook submissionWebhook = this.docuSealServerBroker.CreateSubmissionWebhook(reference);

            // when
            Guid? formSessionId = await this.signingProvider.ReadSigningWebhookAsync(
                signingRequest.TenantId, formWebhook, TestToken);

            Guid? submissionSessionId = await this.signingProvider.ReadSigningWebhookAsync(
                signingRequest.TenantId, submissionWebhook, TestToken);

            // then
            formSessionId.Should().Be(signingRequest.SigningSessionId);
            submissionSessionId.Should().Be(signingRequest.SigningSessionId);
        }

        [Theory]
        [InlineData("""{"event_type":"template.created","data":{"id":1}}""")]
        [InlineData("""{"event_type":"form.completed","data":{"external_id":"customer-7"}}""")]
        [InlineData("""{"event_type":"form.completed","data":{"external_id":null}}""")]
        public async Task ShouldReturnNullOnReadIfWebhookIsAboutSomethingElseAsync(string body)
        {
            // given
            SigningWebhook signingWebhook = this.docuSealServerBroker.SignWebhook(body);

            // when
            Guid? signingSessionId = await this.signingProvider.ReadSigningWebhookAsync(
                Guid.NewGuid(), signingWebhook, TestToken);

            // then
            signingSessionId.Should().BeNull();
        }
    }
}
