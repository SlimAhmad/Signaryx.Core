// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningProviders.Exceptions;
using Signaryx.Core.Tests.Acceptance.Brokers;
using Signaryx.DocuSeal;
using Signaryx.DocuSeal.Models.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests : IClassFixture<DocuSealServerBroker>
    {
        private readonly DocuSealServerBroker docuSealServerBroker;
        private readonly ISigningProvider signingProvider;

        public DocuSealProviderTests(DocuSealServerBroker docuSealServerBroker)
        {
            this.docuSealServerBroker = docuSealServerBroker;
            this.signingProvider = new DocuSealProvider(docuSealServerBroker.Account);
        }

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        private static byte[] CreateRandomContent() =>
            [.. "%PDF-1.7\n"u8, .. RandomNumberGenerator.GetBytes(count: 500)];

        private static SigningRequest CreateSigningRequest(params int[] signingOrders)
        {
            return new SigningRequest
            {
                TenantId = Guid.NewGuid(),
                SigningSessionId = Guid.NewGuid(),
                DocumentName = "Offer letter",
                ExpirationDate = new DateTimeOffset(2030, 5, 6, 8, 9, 10, TimeSpan.FromHours(1)),
                Signers = signingOrders.Select(CreateSigner).ToList()
            };
        }

        private static SigningRequestSigner CreateSigner(int signingOrder)
        {
            var participantId = Guid.NewGuid();

            return new SigningRequestSigner
            {
                ParticipantId = participantId,
                Name = $"Signer {participantId}",
                Email = $"{participantId:N}@example.com",
                SigningOrder = signingOrder,
                Fields =
                [
                    new SigningRequestField
                    {
                        PageNumber = 2,
                        Left = 0.1,
                        Top = 0.2,
                        Width = 0.3,
                        Height = 0.05
                    }
                ]
            };
        }

        private async Task<string> SendAsync(SigningRequest signingRequest, byte[] content = null)
        {
            using var stream = new MemoryStream(content ?? CreateRandomContent());

            return await this.signingProvider.SendSigningRequestAsync(signingRequest, stream, TestToken);
        }

        private static SigningProviderValidationException CreateValidationException(Xeption innerException)
        {
            return new SigningProviderValidationException(
                message: "DocuSeal validation error occurred, fix the errors and try again.",
                innerException);
        }

        private static SigningProviderDependencyException CreateDependencyException(Xeption innerException)
        {
            return new SigningProviderDependencyException(
                message: "DocuSeal dependency error occurred, contact support.",
                innerException);
        }
    }
}
