// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Stampings
{
    public partial class StampingOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldStampApprovedPdfAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Approval inputApproval = CreateRandomApproval();
            Stream inputContent = CreateRandomStream();
            PdfStamp inputStamp = CreateRandomStamp();

            SignatureIdentity retrievedSignatureIdentity =
                CreateActiveSignatureIdentity(inputApproval, randomDateTimeOffset);

            PdfStamp expectedStamp = inputStamp.DeepClone();
            expectedStamp.Image = retrievedSignatureIdentity.Image;
            PdfStamp originalStamp = inputStamp.DeepClone();
            Stream stampedContent = CreateRandomStream();
            Stream expectedContent = stampedContent;
            List<Approval> retrievedApprovals = [];

            var sequence = new MockSequence();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signatureIdentityServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    inputApproval.SignatureIdentityId, randomCancellationToken))
                        .ReturnsAsync(retrievedSignatureIdentity);

            this.approvalServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    inputApproval.DocumentId, randomCancellationToken))
                        .ReturnsAsync(retrievedApprovals);

            this.approvalServiceMock.InSequence(sequence).Setup(service =>
                service.AddApprovalAsync(inputApproval, randomCancellationToken))
                    .ReturnsAsync(inputApproval);

            this.pdfServiceMock.InSequence(sequence).Setup(service =>
                service.StampPdfAsync(
                    inputContent, It.Is(SameStampAs(expectedStamp)), randomCancellationToken))
                        .ReturnsAsync(stampedContent);

            // when
            Stream actualContent =
                await this.stampingOrchestrationService.StampApprovedPdfAsync(
                    inputApproval, inputContent, inputStamp, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);
            inputStamp.Should().BeEquivalentTo(originalStamp);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    inputApproval.SignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.approvalServiceMock.Verify(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    inputApproval.DocumentId, randomCancellationToken),
                        Times.Once);

            this.approvalServiceMock.Verify(service =>
                service.AddApprovalAsync(inputApproval, randomCancellationToken),
                    Times.Once);

            this.pdfServiceMock.Verify(service =>
                service.StampPdfAsync(
                    inputContent, It.Is(SameStampAs(expectedStamp)), randomCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldStampPdfThatIsAlreadyApprovedAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Approval inputApproval = CreateRandomApproval();
            Stream inputContent = CreateRandomStream();
            PdfStamp inputStamp = CreateRandomStamp();

            SignatureIdentity retrievedSignatureIdentity =
                CreateActiveSignatureIdentity(inputApproval, randomDateTimeOffset);

            PdfStamp expectedStamp = inputStamp.DeepClone();
            expectedStamp.Image = retrievedSignatureIdentity.Image;
            PdfStamp originalStamp = inputStamp.DeepClone();
            Stream stampedContent = CreateRandomStream();
            Stream expectedContent = stampedContent;
            Approval existingApproval = inputApproval.DeepClone();
            existingApproval.Id = Guid.NewGuid();
            existingApproval.CreatedDate = GetRandomDateTimeOffset();
            List<Approval> retrievedApprovals = [existingApproval];

            var sequence = new MockSequence();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signatureIdentityServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    inputApproval.SignatureIdentityId, randomCancellationToken))
                        .ReturnsAsync(retrievedSignatureIdentity);

            this.approvalServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    inputApproval.DocumentId, randomCancellationToken))
                        .ReturnsAsync(retrievedApprovals);

            this.pdfServiceMock.InSequence(sequence).Setup(service =>
                service.StampPdfAsync(
                    inputContent, It.Is(SameStampAs(expectedStamp)), randomCancellationToken))
                        .ReturnsAsync(stampedContent);

            // when
            Stream actualContent =
                await this.stampingOrchestrationService.StampApprovedPdfAsync(
                    inputApproval, inputContent, inputStamp, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);
            inputStamp.Should().BeEquivalentTo(originalStamp);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    inputApproval.SignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.approvalServiceMock.Verify(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    inputApproval.DocumentId, randomCancellationToken),
                        Times.Once);

            this.approvalServiceMock.Verify(service =>
                service.AddApprovalAsync(inputApproval, randomCancellationToken),
                    Times.Never);

            this.pdfServiceMock.Verify(service =>
                service.StampPdfAsync(
                    inputContent, It.Is(SameStampAs(expectedStamp)), randomCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
