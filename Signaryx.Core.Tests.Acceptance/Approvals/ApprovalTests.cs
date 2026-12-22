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
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Clients.Approvals.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Tests.Acceptance.Brokers;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.Approvals
{
    [Collection(nameof(ClientTestCollection))]
    public class ApprovalTests
    {
        private readonly ClientBroker clientBroker;

        public ApprovalTests(ClientBroker clientBroker) =>
            this.clientBroker = clientBroker;

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldStoreStampedVersionOnApproveAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            Document document = await AddDocumentAsync(signaryxClient, cancellationToken);

            SignatureIdentity signatureIdentity =
                await AddSignatureIdentityAsync(signaryxClient, document.TenantId, cancellationToken);

            Approval inputApproval = CreateApproval(document, signatureIdentity);

            // when
            Document stampedDocument =
                await signaryxClient.Approvals.ApproveDocumentAsync(
                    inputApproval, CreateStamp(), stampedDocumentId: Guid.NewGuid(), cancellationToken);

            await using Stream originalContent =
                await signaryxClient.Documents.RetrieveDocumentContentAsync(document, cancellationToken);

            await using Stream stampedContent =
                await signaryxClient.Documents.RetrieveDocumentContentAsync(stampedDocument, cancellationToken);

            // then
            stampedDocument.Version.Should().Be(2);
            stampedDocument.OriginalDocumentId.Should().Be(document.Id);
            GetStampedColour(originalContent).Should().Be(SKColors.White);
            GetStampedColour(stampedContent).Should().Be(SKColors.Red);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseToApproveIfDocumentIsNotTheOneApprovedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            Document document = await AddDocumentAsync(signaryxClient, cancellationToken);

            SignatureIdentity signatureIdentity =
                await AddSignatureIdentityAsync(signaryxClient, document.TenantId, cancellationToken);

            Approval inputApproval = CreateApproval(document, signatureIdentity);
            inputApproval.DocumentHash = $"{Guid.NewGuid():N}{Guid.NewGuid():N}";

            // when
            ValueTask<Document> approveDocumentTask =
                signaryxClient.Approvals.ApproveDocumentAsync(
                    inputApproval, CreateStamp(), stampedDocumentId: Guid.NewGuid(), cancellationToken);

            ApprovalClientValidationException actualException =
                await Assert.ThrowsAsync<ApprovalClientValidationException>(
                    approveDocumentTask.AsTask);

            bool isApproved =
                await storageBroker.Approvals.AnyAsync(
                    approval => approval.DocumentId == document.Id, cancellationToken);

            // then
            actualException.InnerException.Data.Contains(nameof(Approval.DocumentHash)).Should().BeTrue();
            isApproved.Should().BeFalse();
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
                Image = CreateImage(),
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

        private static byte[] CreateImage()
        {
            using var bitmap = new SKBitmap(width: 40, height: 40);
            bitmap.Erase(SKColors.Red);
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

        // Shows the first page as a reader does and returns the colour in the middle of the stamp.
        private static SKColor GetStampedColour(Stream pdf)
        {
            using var copy = new MemoryStream();
            pdf.CopyTo(copy);
            using SKBitmap page = Conversion.ToImage(copy.ToArray(), page: 0);

            return page.GetPixel(page.Width / 2, page.Height / 2);
        }
    }
}
