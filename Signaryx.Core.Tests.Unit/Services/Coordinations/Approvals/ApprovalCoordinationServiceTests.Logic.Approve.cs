// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.Approvals
{
    public partial class ApprovalCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldApproveDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Document retrievedDocument = CreateRandomDocument();
            Document olderDocument = CreateRandomDocument();
            olderDocument.Version = retrievedDocument.Version - 1;
            Approval inputApproval = CreateRandomApproval(retrievedDocument);
            PdfStamp inputStamp = CreateRandomStamp();
            Guid inputStampedDocumentId = Guid.NewGuid();
            Stream retrievedContent = CreateRandomStream();
            Stream stampedContent = CreateRandomStream();

            var stampedDocument = new Document
            {
                Id = inputStampedDocumentId,
                TenantId = retrievedDocument.TenantId,
                OriginalDocumentId = retrievedDocument.OriginalDocumentId,
                Version = retrievedDocument.Version + 1,
                Name = retrievedDocument.Name,
                ContentType = retrievedDocument.ContentType,
                CreatedDate = randomDateTimeOffset
            };

            Document addedDocument = CreateRandomDocument();
            Document expectedDocument = addedDocument.DeepClone();
            var sequence = new MockSequence();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(
                    inputApproval.DocumentId, randomCancellationToken))
                        .ReturnsAsync(retrievedDocument);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                        .ReturnsAsync([olderDocument, retrievedDocument]);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentContentAsync(
                    retrievedDocument, randomCancellationToken))
                        .ReturnsAsync(retrievedContent);

            this.stampingOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.StampApprovedPdfAsync(
                    inputApproval, retrievedContent, inputStamp, randomCancellationToken))
                        .ReturnsAsync(stampedContent);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.AddDocumentAsync(
                    It.Is(SameDocumentAs(stampedDocument)), stampedContent, randomCancellationToken))
                        .ReturnsAsync(addedDocument);

            // when
            Document actualDocument =
                await this.approvalCoordinationService.ApproveDocumentAsync(
                    inputApproval, inputStamp, inputStampedDocumentId, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);
            retrievedContent.CanRead.Should().BeFalse();
            stampedContent.CanRead.Should().BeFalse();

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(
                    inputApproval.DocumentId, randomCancellationToken),
                        Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                        Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(
                    retrievedDocument, randomCancellationToken),
                        Times.Once);

            this.stampingOrchestrationServiceMock.Verify(service =>
                service.StampApprovedPdfAsync(
                    inputApproval, retrievedContent, inputStamp, randomCancellationToken),
                        Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.AddDocumentAsync(
                    It.Is(SameDocumentAs(stampedDocument)), stampedContent, randomCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnStampedDocumentOnApproveIfItIsAlreadyStoredAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document retrievedDocument = CreateRandomDocument();
            Approval inputApproval = CreateRandomApproval(retrievedDocument);
            PdfStamp inputStamp = CreateRandomStamp();
            Document stampedDocument = CreateRandomDocument();
            stampedDocument.Version = retrievedDocument.Version + 1;
            stampedDocument.SigningSessionId = null;
            Document signedDocument = CreateRandomDocument();
            signedDocument.Version = stampedDocument.Version + 1;
            Document expectedDocument = stampedDocument.DeepClone();

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(
                    inputApproval.DocumentId, randomCancellationToken))
                        .ReturnsAsync(retrievedDocument);

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                        .ReturnsAsync([retrievedDocument, stampedDocument, signedDocument]);

            this.stampingOrchestrationServiceMock.Setup(service =>
                service.VerifyApprovalAsync(inputApproval, randomCancellationToken))
                    .ReturnsAsync(inputApproval);

            // when
            Document actualDocument =
                await this.approvalCoordinationService.ApproveDocumentAsync(
                    inputApproval, inputStamp, stampedDocument.Id, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(
                    inputApproval.DocumentId, randomCancellationToken),
                        Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                        Times.Once);

            this.stampingOrchestrationServiceMock.Verify(service =>
                service.VerifyApprovalAsync(inputApproval, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
