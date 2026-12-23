// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests
    {
        [Fact]
        public async Task ShouldSendSigningRequestAsync()
        {
            // given
            byte[] content = CreateRandomContent();
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: [3, 7, 3]);
            SigningRequestSigner secondSigner = signingRequest.Signers[1];

            // when
            string reference = await SendAsync(signingRequest, content);

            // then
            reference.Should().MatchRegex("^[0-9]+$");
            JsonObject sentRequest = this.docuSealServerBroker.LastSubmissionRequest;
            ((string)sentRequest["name"]).Should().Be("Offer letter");
            ((string)sentRequest["order"]).Should().Be("preserved");
            ((string)sentRequest["expire_at"]).Should().Be("2030-05-06 07:09:10 UTC");
            ((bool)sentRequest["remove_tags"]).Should().BeFalse();
            ((string)sentRequest["documents"][0]["file"]).Should().Be(Convert.ToBase64String(content));

            JsonArray submitters = sentRequest["submitters"].AsArray();
            submitters.Select(submitter => (int)submitter["order"]).Should().Equal(0, 1, 0);
            ((string)submitters[1]["name"]).Should().Be(secondSigner.Name);
            ((string)submitters[1]["email"]).Should().Be(secondSigner.Email);

            ((string)submitters[1]["external_id"]).Should().Be(
                $"signaryx:{signingRequest.SigningSessionId}:{secondSigner.ParticipantId}");

            JsonNode field = sentRequest["documents"][0]["fields"][1];
            ((string)field["type"]).Should().Be("signature");
            ((string)field["role"]).Should().Be((string)submitters[1]["role"]);
            ((bool)field["required"]).Should().BeTrue();

            field["areas"][0].ToJsonString().Should().Be(
                """{"x":0.1,"y":0.2,"w":0.3,"h":0.05,"page":2}""");
        }

        [Fact]
        public async Task ShouldReturnExistingRequestOnRepeatedSendAsync()
        {
            // given
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: [0, 1]);
            string expectedReference = await SendAsync(signingRequest);

            // when
            string actualReference = await SendAsync(signingRequest);

            // then
            actualReference.Should().Be(expectedReference);

            this.docuSealServerBroker.CountSubmissions(signingRequest.SigningSessionId)
                .Should().Be(1);
        }
    }
}
