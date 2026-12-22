// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using PDFtoImage;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Clients.SignedDocuments.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.SigningSessions
{
    public partial class SigningSessionTests
    {
        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldCreateSignedDocumentWithEverySignatureAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 2]);

            List<SignatureField> signatureFields =
                CreateSignatureFields(signingSession, participants);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields, cancellationToken);

            await signaryxClient.SigningSessions.SignDocumentAsync(
                CreateSigningAction(signingSession, participants[0]),
                CreateImage(SKColors.Red),
                cancellationToken);

            await signaryxClient.SigningSessions.SignDocumentAsync(
                CreateSigningAction(signingSession, participants[1]),
                CreateImage(SKColors.Blue),
                cancellationToken);

            // when
            Document signedDocument =
                await signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            Document repeatedDocument =
                await signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            Document originalDocument =
                await signaryxClient.Documents.RetrieveDocumentByIdAsync(
                    signingSession.DocumentId, cancellationToken);

            await using Stream signedContent =
                await signaryxClient.Documents.RetrieveDocumentContentAsync(signedDocument, cancellationToken);

            await using Stream originalContent =
                await signaryxClient.Documents.RetrieveDocumentContentAsync(originalDocument, cancellationToken);

            // then
            signedDocument.Version.Should().Be(2);
            signedDocument.OriginalDocumentId.Should().Be(originalDocument.Id);
            repeatedDocument.Id.Should().Be(signedDocument.Id);
            repeatedDocument.Hash.Should().Be(signedDocument.Hash);

            GetSignatureColours(signedContent, signatureFields)
                .Should().Equal(SKColors.Red, SKColors.Blue);

            GetSignatureColours(originalContent, signatureFields)
                .Should().Equal(SKColors.White, SKColors.White);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseSignedDocumentIfSomeoneHasNotSignedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 2]);

            List<SignatureField> signatureFields =
                CreateSignatureFields(signingSession, participants);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields, cancellationToken);

            await signaryxClient.SigningSessions.SignDocumentAsync(
                CreateSigningAction(signingSession, participants[0]),
                CreateImage(SKColors.Red),
                cancellationToken);

            // when
            ValueTask<Document> createSignedDocumentTask =
                signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            await Assert.ThrowsAsync<SignedDocumentClientValidationException>(
                createSignedDocumentTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseSignedDocumentOfAnotherTenantAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 2]);

            List<SignatureField> signatureFields =
                CreateSignatureFields(signingSession, participants);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields, cancellationToken);

            await signaryxClient.SigningSessions.SignDocumentAsync(
                CreateSigningAction(signingSession, participants[0]),
                CreateImage(SKColors.Red),
                cancellationToken);

            await signaryxClient.SigningSessions.SignDocumentAsync(
                CreateSigningAction(signingSession, participants[1]),
                CreateImage(SKColors.Blue),
                cancellationToken);

            // when
            ValueTask<Document> createSignedDocumentTask =
                signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                    tenantId: Guid.NewGuid(), signingSession.Id, cancellationToken);

            // then
            await Assert.ThrowsAsync<SignedDocumentClientValidationException>(
                createSignedDocumentTask.AsTask);
        }

        // Shows the first page as a reader does and returns the colour in the middle of each signature.
        private static List<SKColor> GetSignatureColours(Stream pdf, List<SignatureField> signatureFields)
        {
            using var copy = new MemoryStream();
            pdf.CopyTo(copy);
            using SKBitmap page = Conversion.ToImage(copy.ToArray(), page: 0);

            return signatureFields.Select(signatureField =>
                page.GetPixel(
                    x: (int)(page.Width * (signatureField.Left + (signatureField.Width / 2))),
                    y: (int)(page.Height * (signatureField.Top + (signatureField.Height / 2)))))
                        .ToList();
        }
    }
}
