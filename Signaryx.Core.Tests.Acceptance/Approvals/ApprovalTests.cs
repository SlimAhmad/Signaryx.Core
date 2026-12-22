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
using Microsoft.Extensions.Logging.Abstractions;
using PdfSharp.Pdf;
using PDFtoImage;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Files;
using Signaryx.Core.Brokers.Hashes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Pdfs;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Services.Coordinations.Approvals;
using Signaryx.Core.Services.Foundations.Approvals;
using Signaryx.Core.Services.Foundations.Documents;
using Signaryx.Core.Services.Foundations.Files;
using Signaryx.Core.Services.Foundations.Hashes;
using Signaryx.Core.Services.Foundations.Pdfs;
using Signaryx.Core.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Services.Orchestrations.Stampings;
using Signaryx.Core.Tests.Acceptance.Brokers;
using Signaryx.FileSystem;
using Signaryx.Pdf;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.Approvals
{
    [Collection(nameof(ClientTestCollection))]
    public class ApprovalTests : IDisposable
    {
        private readonly ClientBroker clientBroker;
        private readonly string rootFolder;

        public ApprovalTests(ClientBroker clientBroker)
        {
            this.clientBroker = clientBroker;
            this.rootFolder = Directory.CreateTempSubdirectory(prefix: "signaryx-").FullName;
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldStoreStampedVersionOnApproveAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            IDocumentOrchestrationService documentOrchestrationService =
                CreateDocumentOrchestrationService(storageBroker);

            Document document = await AddDocumentAsync(documentOrchestrationService, cancellationToken);

            SignatureIdentity signatureIdentity =
                await AddSignatureIdentityAsync(storageBroker, document.TenantId, cancellationToken);

            Approval inputApproval = CreateApproval(document, signatureIdentity);

            // when
            Document stampedDocument =
                await CreateApprovalCoordinationService(storageBroker).ApproveDocumentAsync(
                    inputApproval, CreateStamp(), stampedDocumentId: Guid.NewGuid(), cancellationToken);

            await using Stream originalContent =
                await documentOrchestrationService.RetrieveDocumentContentAsync(document, cancellationToken);

            await using Stream stampedContent =
                await documentOrchestrationService.RetrieveDocumentContentAsync(stampedDocument, cancellationToken);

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

            Document document =
                await AddDocumentAsync(CreateDocumentOrchestrationService(storageBroker), cancellationToken);

            SignatureIdentity signatureIdentity =
                await AddSignatureIdentityAsync(storageBroker, document.TenantId, cancellationToken);

            Approval inputApproval = CreateApproval(document, signatureIdentity);
            inputApproval.DocumentHash = $"{Guid.NewGuid():N}{Guid.NewGuid():N}";

            // when
            ValueTask<Document> approveDocumentTask =
                CreateApprovalCoordinationService(storageBroker).ApproveDocumentAsync(
                    inputApproval, CreateStamp(), stampedDocumentId: Guid.NewGuid(), cancellationToken);

            ApprovalCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationValidationException>(
                    approveDocumentTask.AsTask);

            bool isApproved =
                await storageBroker.Approvals.AnyAsync(
                    approval => approval.DocumentId == document.Id, cancellationToken);

            // then
            actualException.InnerException.Data.Contains(nameof(Approval.DocumentHash)).Should().BeTrue();
            isApproved.Should().BeFalse();
        }

        public void Dispose() =>
            Directory.Delete(this.rootFolder, recursive: true);

        private IApprovalCoordinationService CreateApprovalCoordinationService(StorageBroker storageBroker)
        {
            return new ApprovalCoordinationService(
                documentOrchestrationService: CreateDocumentOrchestrationService(storageBroker),
                stampingOrchestrationService: CreateStampingOrchestrationService(storageBroker),
                dateTimeBroker: new DateTimeBroker(),
                loggingBroker: CreateLoggingBroker());
        }

        private IDocumentOrchestrationService CreateDocumentOrchestrationService(StorageBroker storageBroker)
        {
            LoggingBroker loggingBroker = CreateLoggingBroker();
            var fileBroker = new FileBroker(new FileSystemStorageProvider(this.rootFolder));

            return new DocumentOrchestrationService(
                hashService: new HashService(new HashBroker(), loggingBroker),
                fileService: new FileService(fileBroker, loggingBroker),
                documentService: new DocumentService(storageBroker, new DateTimeBroker(), loggingBroker),
                loggingBroker: loggingBroker);
        }

        private static async ValueTask<Document> AddDocumentAsync(
            IDocumentOrchestrationService documentOrchestrationService,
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

            return await documentOrchestrationService.AddDocumentAsync(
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
            StorageBroker storageBroker,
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

            return await CreateSignatureIdentityService(storageBroker).AddSignatureIdentityAsync(
                signatureIdentity, cancellationToken);
        }

        private static IStampingOrchestrationService CreateStampingOrchestrationService(StorageBroker storageBroker)
        {
            LoggingBroker loggingBroker = CreateLoggingBroker();
            var dateTimeBroker = new DateTimeBroker();

            return new StampingOrchestrationService(
                signatureIdentityService: CreateSignatureIdentityService(storageBroker),
                approvalService: new ApprovalService(storageBroker, dateTimeBroker, loggingBroker),
                pdfService: new PdfService(new PdfEngineBroker(new PdfEngine()), loggingBroker),
                dateTimeBroker: dateTimeBroker,
                loggingBroker: loggingBroker);
        }

        private static SignatureIdentityService CreateSignatureIdentityService(StorageBroker storageBroker) =>
            new SignatureIdentityService(storageBroker, new DateTimeBroker(), CreateLoggingBroker());

        private static LoggingBroker CreateLoggingBroker() =>
            new LoggingBroker(NullLogger<LoggingBroker>.Instance);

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
