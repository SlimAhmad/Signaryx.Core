// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Blazor.Models.Views.ApprovalViews;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.ApprovalViews
{
    public partial class ApprovalViewServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveDocumentAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            ApprovalView inputApprovalView = CreateApprovalView();
            byte[] expectedContent = Guid.NewGuid().ToByteArray();
            Document document = SetupDocument(inputApprovalView, expectedContent);

            var expectedDocumentView = new ApprovalDocumentView
            {
                Id = document.Id,
                Name = document.Name,
                Version = document.Version,
                Hash = document.Hash,
                Content = expectedContent
            };

            // when
            ApprovalDocumentView actualDocumentView =
                await this.approvalViewService.RetrieveDocumentAsync(inputApprovalView, cancellationToken);

            // then
            actualDocumentView.Should().BeEquivalentTo(expectedDocumentView);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentByIdAsync(inputApprovalView.DocumentId, cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentContentAsync(document, cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldApproveDocumentAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            ApprovalView inputApprovalView = CreateApprovalView();
            DateTimeOffset now = DateTimeOffset.UtcNow;
            Guid approvalId = Guid.NewGuid();
            Guid approvedDocumentId = Guid.NewGuid();
            byte[] expectedContent = Guid.NewGuid().ToByteArray();
            Document document = SetupDocument(inputApprovalView, content: []);

            Document approvedDocument =
                CreateDocument(approvedDocumentId, inputApprovalView.TenantId, version: 2);

            var expectedDocumentView = new ApprovalDocumentView
            {
                Id = approvedDocument.Id,
                Name = approvedDocument.Name,
                Version = approvedDocument.Version,
                Hash = approvedDocument.Hash,
                Content = expectedContent
            };

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(now);

            this.identifierBrokerMock.SetupSequence(broker =>
                broker.GetIdentifierAsync(cancellationToken))
                    .ReturnsAsync(approvalId)
                    .ReturnsAsync(approvedDocumentId);

            this.signaryxBrokerMock.Setup(broker =>
                broker.ApproveDocumentAsync(
                    It.IsAny<Approval>(), It.IsAny<PdfStamp>(), approvedDocumentId, cancellationToken))
                        .ReturnsAsync(approvedDocument);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentContentAsync(approvedDocument, cancellationToken))
                    .ReturnsAsync(new MemoryStream(expectedContent));

            // when
            ApprovalDocumentView actualDocumentView =
                await this.approvalViewService.ApproveDocumentAsync(inputApprovalView, cancellationToken);

            // then
            actualDocumentView.Should().BeEquivalentTo(expectedDocumentView);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentByIdAsync(inputApprovalView.DocumentId, cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.ApproveDocumentAsync(
                    It.Is<Approval>(approval =>
                        approval.Id == approvalId
                            && approval.TenantId == inputApprovalView.TenantId
                            && approval.DocumentId == document.Id
                            && approval.DocumentHash == document.Hash
                            && approval.SignatureIdentityId == inputApprovalView.SignatureIdentityId
                            && approval.ApproverId == inputApprovalView.ApproverId
                            && approval.CreatedDate == now),
                    It.Is<PdfStamp>(stamp =>
                        stamp.PageNumber == inputApprovalView.PageNumber
                            && stamp.Left == inputApprovalView.Left
                            && stamp.Top == inputApprovalView.Top
                            && stamp.Width == inputApprovalView.Width
                            && stamp.Height == inputApprovalView.Height),
                    approvedDocumentId,
                    cancellationToken),
                        Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentContentAsync(approvedDocument, cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private Document SetupDocument(ApprovalView approvalView, byte[] content)
        {
            Document document = CreateDocument(approvalView.DocumentId, approvalView.TenantId, version: 1);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentByIdAsync(approvalView.DocumentId, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(document);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentContentAsync(document, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new MemoryStream(content));

            return document;
        }
    }
}
