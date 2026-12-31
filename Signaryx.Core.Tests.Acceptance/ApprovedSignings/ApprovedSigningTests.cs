// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using PdfSharp.Pdf;
using PDFtoImage;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Clients.ApprovedSignings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.ApprovedSignings
{
    [Collection(nameof(ClientTestCollection))]
    public class ApprovedSigningTests
    {
        private readonly ClientBroker clientBroker;

        public ApprovedSigningTests(ClientBroker clientBroker) =>
            this.clientBroker = clientBroker;

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldStampSendAndCollectSignatureAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            ApprovedSigning approvedSigning =
                await CreateApprovedSigningAsync(signaryxClient, cancellationToken);

            SigningSession inputSigningSession = approvedSigning.SigningSession;

            // when
            SigningSession sentSession =
                await signaryxClient.ApprovedSignings.ApproveAndSendDocumentAsync(
                    approvedSigning, cancellationToken);

            Document stampedDocument =
                await signaryxClient.Documents.RetrieveDocumentByIdAsync(
                    inputSigningSession.DocumentId, cancellationToken);

            SigningSession completedSession =
                await signaryxClient.SigningSessions.SignDocumentAsync(
                    CreateSigningAction(approvedSigning), CreateImage(SKColors.Blue), cancellationToken);

            Document signedDocument =
                await signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                    inputSigningSession.TenantId, inputSigningSession.Id, cancellationToken);

            await using Stream stampedContent =
                await signaryxClient.Documents.RetrieveDocumentContentAsync(stampedDocument, cancellationToken);

            await using Stream signedContent =
                await signaryxClient.Documents.RetrieveDocumentContentAsync(signedDocument, cancellationToken);

            // then
            sentSession.Status.Should().Be(SigningSessionStatus.InProgress);
            completedSession.Status.Should().Be(SigningSessionStatus.Completed);
            stampedDocument.Version.Should().Be(2);
            stampedDocument.OriginalDocumentId.Should().Be(approvedSigning.Approval.DocumentId);
            signedDocument.Version.Should().Be(3);
            GetColour(stampedContent, left: 0.5, top: 0.5).Should().Be(SKColors.Red);
            GetColour(stampedContent, left: 0.2, top: 0.8).Should().Be(SKColors.White);
            GetColour(signedContent, left: 0.5, top: 0.5).Should().Be(SKColors.Red);
            GetColour(signedContent, left: 0.2, top: 0.8).Should().Be(SKColors.Blue);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldFinishRepeatedRequestWithoutApprovingTwiceAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ApprovedSigning approvedSigning =
                await CreateApprovedSigningAsync(signaryxClient, cancellationToken);

            Guid approvedDocumentId = approvedSigning.Approval.DocumentId;
            approvedSigning.SignatureFields[0].PageNumber = 2;

            // when
            ValueTask<SigningSession> sendToMissingPageTask =
                signaryxClient.ApprovedSignings.ApproveAndSendDocumentAsync(
                    approvedSigning, cancellationToken);

            await Assert.ThrowsAsync<ApprovedSigningClientValidationException>(
                sendToMissingPageTask.AsTask);

            approvedSigning.SignatureFields[0].PageNumber = 1;

            SigningSession sentSession =
                await signaryxClient.ApprovedSignings.ApproveAndSendDocumentAsync(
                    approvedSigning, cancellationToken);

            SigningSession repeatedSession =
                await signaryxClient.ApprovedSignings.ApproveAndSendDocumentAsync(
                    approvedSigning, cancellationToken);

            int approvalCount =
                await storageBroker.Approvals.CountAsync(
                    approval => approval.DocumentId == approvedDocumentId, cancellationToken);

            int versionCount =
                await storageBroker.Documents.CountAsync(
                    document => document.OriginalDocumentId == approvedDocumentId, cancellationToken);

            // then
            sentSession.Status.Should().Be(SigningSessionStatus.InProgress);
            repeatedSession.Status.Should().Be(SigningSessionStatus.InProgress);
            approvalCount.Should().Be(1);
            versionCount.Should().Be(2);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSendStampedDocumentThroughProviderAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            ApprovedSigning approvedSigning =
                await CreateApprovedSigningAsync(signaryxClient, cancellationToken);

            Guid signingSessionId = approvedSigning.SigningSession.Id;
            approvedSigning.SigningSession.ProviderName = "DocuSeal";

            // when
            SigningSession sentSession =
                await signaryxClient.ApprovedSignings.ApproveAndSendDocumentAsync(
                    approvedSigning, cancellationToken);

            SigningSession repeatedSession =
                await signaryxClient.ApprovedSignings.ApproveAndSendDocumentAsync(
                    approvedSigning, cancellationToken);

            // then
            sentSession.Status.Should().Be(SigningSessionStatus.InProgress);
            repeatedSession.Status.Should().Be(SigningSessionStatus.InProgress);
            this.clientBroker.DocuSealServerBroker.CountSubmissions(signingSessionId).Should().Be(1);
        }

        private static async ValueTask<ApprovedSigning> CreateApprovedSigningAsync(
            ISignaryxClient signaryxClient,
            CancellationToken cancellationToken)
        {
            Document document = await AddDocumentAsync(signaryxClient, cancellationToken);

            SignatureIdentity signatureIdentity =
                await AddSignatureIdentityAsync(signaryxClient, document.TenantId, cancellationToken);

            DateTimeOffset currentDate = DateTimeOffset.UtcNow;

            var signingSession = new SigningSession
            {
                Id = Guid.NewGuid(),
                TenantId = document.TenantId,
                DocumentId = Guid.NewGuid(),
                Status = SigningSessionStatus.Created,
                ExpirationDate = currentDate.AddDays(7),
                CreatedBy = signatureIdentity.UserId,
                CreatedDate = currentDate,
                UpdatedDate = currentDate
            };

            var participant = new Participant
            {
                Id = Guid.NewGuid(),
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                Name = "Customer",
                Email = "customer@example.com",
                Role = "Customer",
                SigningOrder = 1,
                Status = ParticipantStatus.Pending,
                CreatedDate = currentDate
            };

            var signatureField = new SignatureField
            {
                Id = Guid.NewGuid(),
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ParticipantId = participant.Id,
                PageNumber = 1,
                Left = 0.1,
                Top = 0.7,
                Width = 0.2,
                Height = 0.2,
                CreatedDate = currentDate
            };

            return new ApprovedSigning
            {
                Approval = CreateApproval(document, signatureIdentity),
                Stamp = CreateStamp(),
                SigningSession = signingSession,
                Participants = [participant],
                SignatureFields = [signatureField]
            };
        }

        private static SigningAction CreateSigningAction(ApprovedSigning approvedSigning)
        {
            Participant participant = approvedSigning.Participants.Single();

            return new SigningAction
            {
                TenantId = participant.TenantId,
                SigningSessionId = participant.SigningSessionId,
                ParticipantId = participant.Id,
                ActorId = participant.Email
            };
        }

        private static async ValueTask<Document> AddDocumentAsync(
            ISignaryxClient signaryxClient,
            CancellationToken cancellationToken)
        {
            Guid documentId = Guid.NewGuid();

            var document = new Document
            {
                Id = documentId,
                TenantId = Guid.NewGuid(),
                OriginalDocumentId = documentId,
                Version = 1,
                Name = "Offer letter.pdf",
                ContentType = "application/pdf",
                CreatedDate = DateTimeOffset.UtcNow
            };

            return await signaryxClient.Documents.AddDocumentAsync(
                document, new MemoryStream(CreatePdf()), cancellationToken);
        }

        private static Approval CreateApproval(Document document, SignatureIdentity signatureIdentity)
        {
            return new Approval
            {
                Id = Guid.NewGuid(),
                TenantId = document.TenantId,
                DocumentId = document.Id,
                DocumentHash = document.Hash,
                SignatureIdentityId = signatureIdentity.Id,
                ApproverId = signatureIdentity.UserId,
                CreatedDate = DateTimeOffset.UtcNow
            };
        }

        private static async ValueTask<SignatureIdentity> AddSignatureIdentityAsync(
            ISignaryxClient signaryxClient,
            Guid tenantId,
            CancellationToken cancellationToken)
        {
            DateTimeOffset currentDate = DateTimeOffset.UtcNow;

            var signatureIdentity = new SignatureIdentity
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                UserId = Guid.NewGuid().ToString(),
                Name = "Ada Obi",
                Title = "Business Development Manager",
                Image = CreateImage(SKColors.Red),
                EffectiveDate = currentDate,
                RevokedDate = null,
                CreatedDate = currentDate
            };

            return await signaryxClient.SignatureIdentities.AddSignatureIdentityAsync(
                signatureIdentity, cancellationToken);
        }

        private static PdfStamp CreateStamp()
        {
            return new PdfStamp
            {
                PageNumber = 1,
                Left = 0.4,
                Top = 0.4,
                Width = 0.2,
                Height = 0.2
            };
        }

        private static byte[] CreateImage(SKColor colour)
        {
            using var bitmap = new SKBitmap(width: 40, height: 40);
            bitmap.Erase(colour);
            using SKData data = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return data.ToArray();
        }

        private static byte[] CreatePdf()
        {
            using var document = new PdfDocument();
            document.AddPage();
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
