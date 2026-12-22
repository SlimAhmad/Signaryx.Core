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
using PDFtoImage;
using PdfSharp.Pdf;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Pdfs;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions;
using Signaryx.Core.Services.Foundations.Approvals;
using Signaryx.Core.Services.Foundations.Pdfs;
using Signaryx.Core.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Services.Orchestrations.Stampings;
using Signaryx.Core.Services.Processings.SignatureIdentities;
using Signaryx.Core.Tests.Acceptance.Brokers;
using Signaryx.Pdf;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.Stampings
{
    [Collection(nameof(ClientTestCollection))]
    public class StampingTests
    {
        private readonly ClientBroker clientBroker;

        public StampingTests(ClientBroker clientBroker) =>
            this.clientBroker = clientBroker;

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldStampApprovedPdfOnceApprovedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            byte[] inputPdf = CreatePdf();
            SignatureIdentity signatureIdentity = await AddSignatureIdentityAsync(storageBroker, cancellationToken);
            Approval firstApproval = CreateApproval(signatureIdentity);
            Approval secondApproval = CreateApproval(signatureIdentity);
            secondApproval.DocumentId = firstApproval.DocumentId;
            secondApproval.DocumentHash = firstApproval.DocumentHash;

            IStampingOrchestrationService stampingOrchestrationService =
                CreateStampingOrchestrationService(storageBroker);

            // when
            await using Stream firstPdf =
                await stampingOrchestrationService.StampApprovedPdfAsync(
                    firstApproval, new MemoryStream(inputPdf), CreateStamp(), cancellationToken);

            await using Stream secondPdf =
                await stampingOrchestrationService.StampApprovedPdfAsync(
                    secondApproval, new MemoryStream(inputPdf), CreateStamp(), cancellationToken);

            Approval storedApproval =
                await storageBroker.Approvals.SingleAsync(
                    approval => approval.DocumentId == firstApproval.DocumentId, cancellationToken);

            // then
            storedApproval.Id.Should().Be(firstApproval.Id);
            storedApproval.ApproverId.Should().Be(signatureIdentity.UserId);
            GetStampedColour(new MemoryStream(inputPdf)).Should().Be(SKColors.White);
            GetStampedColour(firstPdf).Should().Be(SKColors.Red);
            GetStampedColour(secondPdf).Should().Be(SKColors.Red);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseToStampIfSignatureIsRevokedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SignatureIdentity signatureIdentity = await AddSignatureIdentityAsync(storageBroker, cancellationToken);

            await CreateSignatureIdentityProcessingService(storageBroker).RevokeSignatureIdentityAsync(
                signatureIdentity.Id, cancellationToken);

            Approval inputApproval = CreateApproval(signatureIdentity);

            // when . then
            await AssertRefusedAsync(
                storageBroker, inputApproval, nameof(Approval.SignatureIdentityId), cancellationToken);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseToStampIfApproverIsNotSignerAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SignatureIdentity signatureIdentity = await AddSignatureIdentityAsync(storageBroker, cancellationToken);
            Approval inputApproval = CreateApproval(signatureIdentity);
            inputApproval.ApproverId = Guid.NewGuid().ToString();

            // when . then
            await AssertRefusedAsync(
                storageBroker, inputApproval, nameof(Approval.ApproverId), cancellationToken);
        }

        private static async ValueTask AssertRefusedAsync(
            StorageBroker storageBroker,
            Approval approval,
            string expectedKey,
            CancellationToken cancellationToken)
        {
            ValueTask<Stream> stampApprovedPdfTask =
                CreateStampingOrchestrationService(storageBroker).StampApprovedPdfAsync(
                    approval, new MemoryStream(CreatePdf()), CreateStamp(), cancellationToken);

            StampingOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
                    stampApprovedPdfTask.AsTask);

            bool isApproved =
                await storageBroker.Approvals.AnyAsync(
                    storedApproval => storedApproval.DocumentId == approval.DocumentId, cancellationToken);

            actualException.InnerException.Data.Contains(expectedKey).Should().BeTrue();
            isApproved.Should().BeFalse();
        }

        private static async ValueTask<SignatureIdentity> AddSignatureIdentityAsync(
            StorageBroker storageBroker,
            CancellationToken cancellationToken)
        {
            DateTimeOffset currentDate = DateTimeOffset.UtcNow;

            var signatureIdentity = new SignatureIdentity
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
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

        private static SignatureIdentityProcessingService CreateSignatureIdentityProcessingService(
            StorageBroker storageBroker)
        {
            return new SignatureIdentityProcessingService(
                signatureIdentityService: CreateSignatureIdentityService(storageBroker),
                dateTimeBroker: new DateTimeBroker(),
                loggingBroker: CreateLoggingBroker());
        }

        private static SignatureIdentityService CreateSignatureIdentityService(StorageBroker storageBroker) =>
            new SignatureIdentityService(storageBroker, new DateTimeBroker(), CreateLoggingBroker());

        private static LoggingBroker CreateLoggingBroker() =>
            new LoggingBroker(NullLogger<LoggingBroker>.Instance);

        private static Approval CreateApproval(SignatureIdentity signatureIdentity)
        {
            return new Approval
            {
                Id = Guid.NewGuid(),
                TenantId = signatureIdentity.TenantId,
                DocumentId = Guid.NewGuid(),
                DocumentHash = $"{Guid.NewGuid():N}{Guid.NewGuid():N}",
                SignatureIdentityId = signatureIdentity.Id,
                ApproverId = signatureIdentity.UserId,
                CreatedDate = DateTimeOffset.UtcNow
            };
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
