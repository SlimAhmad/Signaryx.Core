// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using PdfSharp.Pdf;
using PDFtoImage;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Clients.SigningInvitations.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.SigningInvitations;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.SigningInvitations
{
    [Collection(nameof(ClientTestCollection))]
    public class SigningInvitationTests
    {
        private readonly ClientBroker clientBroker;

        public SigningInvitationTests(ClientBroker clientBroker) =>
            this.clientBroker = clientBroker;

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSendDocumentAndCollectSignatureAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningInvitation signingInvitation = CreateSigningInvitation();
            InvitedSigner signer = signingInvitation.Signers[0];

            var signingAction = new SigningAction
            {
                TenantId = signingInvitation.TenantId,
                SigningSessionId = signingInvitation.Id,
                ParticipantId = signer.Id,
                ActorId = signer.Email
            };

            // when
            SigningSession sentSession =
                await signaryxClient.SigningInvitations.SendDocumentAsync(
                    signingInvitation, cancellationToken);

            SigningSession completedSession =
                await signaryxClient.SigningSessions.SignDocumentAsync(
                    signingAction, CreateImage(SKColors.Blue), cancellationToken);

            Document signedDocument =
                await signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                    signingInvitation.TenantId, signingInvitation.Id, cancellationToken);

            await using Stream signedContent =
                await signaryxClient.Documents.RetrieveDocumentContentAsync(signedDocument, cancellationToken);

            // then
            sentSession.Status.Should().Be(SigningSessionStatus.InProgress);
            sentSession.CreatedBy.Should().Be(signingInvitation.SentBy);
            completedSession.Status.Should().Be(SigningSessionStatus.Completed);
            signedDocument.OriginalDocumentId.Should().Be(signingInvitation.DocumentId);
            signedDocument.Name.Should().Be(signingInvitation.DocumentName);
            GetColour(signedContent, left: 0.25, top: 0.84).Should().Be(SKColors.Blue);
            GetColour(signedContent, left: 0.25, top: 0.5).Should().Be(SKColors.White);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldFinishRepeatedInvitationWithoutStoringTwiceAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningInvitation signingInvitation = CreateSigningInvitation();
            Guid documentId = signingInvitation.DocumentId;
            signingInvitation.Signers[0].Places[0].PageNumber = 2;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            // when
            ValueTask<SigningSession> sendToMissingPageTask =
                signaryxClient.SigningInvitations.SendDocumentAsync(
                    signingInvitation, cancellationToken);

            await Assert.ThrowsAsync<SigningInvitationClientValidationException>(
                sendToMissingPageTask.AsTask);

            signingInvitation.Signers[0].Places[0].PageNumber = 1;

            SigningSession sentSession =
                await signaryxClient.SigningInvitations.SendDocumentAsync(
                    signingInvitation, cancellationToken);

            SigningSession repeatedSession =
                await signaryxClient.SigningInvitations.SendDocumentAsync(
                    signingInvitation, cancellationToken);

            int documentCount =
                await storageBroker.Documents.CountAsync(
                    document => document.OriginalDocumentId == documentId, cancellationToken);

            // then
            sentSession.Status.Should().Be(SigningSessionStatus.InProgress);
            repeatedSession.Status.Should().Be(SigningSessionStatus.InProgress);
            documentCount.Should().Be(1);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseRepeatedInvitationWithOtherContentAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningInvitation signingInvitation = CreateSigningInvitation();

            await signaryxClient.SigningInvitations.SendDocumentAsync(
                signingInvitation, cancellationToken);

            using var changedContent = new MemoryStream(CreatePdf(pageCount: 2));
            signingInvitation.Content = changedContent;

            // when
            ValueTask<SigningSession> sendChangedDocumentTask =
                signaryxClient.SigningInvitations.SendDocumentAsync(
                    signingInvitation, cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningInvitationClientValidationException>(
                sendChangedDocumentTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSendDocumentThroughProviderAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningInvitation signingInvitation = CreateSigningInvitation();
            signingInvitation.ProviderName = "DocuSeal";

            // when
            SigningSession sentSession =
                await signaryxClient.SigningInvitations.SendDocumentAsync(
                    signingInvitation, cancellationToken);

            SigningSession repeatedSession =
                await signaryxClient.SigningInvitations.SendDocumentAsync(
                    signingInvitation, cancellationToken);

            // then
            sentSession.Status.Should().Be(SigningSessionStatus.InProgress);
            repeatedSession.Status.Should().Be(SigningSessionStatus.InProgress);
            this.clientBroker.DocuSealServerBroker.CountSubmissions(signingInvitation.Id).Should().Be(1);
        }

        private static SigningInvitation CreateSigningInvitation()
        {
            return new SigningInvitation
            {
                TenantId = Guid.NewGuid(),
                DocumentName = "Offer letter.pdf",
                Content = new MemoryStream(CreatePdf(pageCount: 1)),
                SentBy = "hr@example.com",
                ExpirationDate = DateTimeOffset.UtcNow.AddDays(7),

                Signers =
                [
                    new InvitedSigner
                    {
                        Name = "Ada Obi",
                        Email = "ada@example.com",
                        Places = [new SignaturePlace { Left = 0.1, Top = 0.8 }]
                    }
                ]
            };
        }

        private static byte[] CreateImage(SKColor colour)
        {
            using var bitmap = new SKBitmap(width: 40, height: 40);
            bitmap.Erase(colour);
            using SKData data = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return data.ToArray();
        }

        private static byte[] CreatePdf(int pageCount)
        {
            using var document = new PdfDocument();

            for (int page = 0; page < pageCount; page++)
            {
                document.AddPage();
            }

            using var pdf = new MemoryStream();
            document.Save(pdf);

            return pdf.ToArray();
        }

        // Shows the first page as a reader does and returns the colour in the middle of a signature.
        private static SKColor GetColour(Stream pdf, double left, double top)
        {
            pdf.Position = 0;
            using var copy = new MemoryStream();
            pdf.CopyTo(copy);
            using SKBitmap page = Conversion.ToImage(copy.ToArray(), page: 0);

            return page.GetPixel((int)(page.Width * left), (int)(page.Height * top));
        }
    }
}
