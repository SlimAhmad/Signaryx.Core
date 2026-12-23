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
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Samples.Blazor.Models.Views.ApprovalViews;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.ApprovalViews
{
    public partial class ApprovalViewServiceTests
    {
        [Fact]
        public async Task ShouldApproveDocumentAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            ApprovalView inputApprovalView = CreateApprovalView();
            byte[] approvedContent = Guid.NewGuid().ToByteArray();
            string documentHash = GetRandomString();
            SignatureIdentity savedSignature = null;
            Document storedDocument = null;

            var approvedDocument = new Document
            {
                Version = 2,
                Name = GetRandomString(),
                Hash = GetRandomString()
            };

            var expectedApprovedDocumentView = new ApprovedDocumentView
            {
                Name = approvedDocument.Name,
                Version = approvedDocument.Version,
                Hash = approvedDocument.Hash,
                Content = approvedContent
            };

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(DateTimeOffset.UtcNow);

            this.identifierBrokerMock.Setup(broker =>
                broker.GetIdentifierAsync())
                    .Returns(() => ValueTask.FromResult(Guid.NewGuid()));

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddDocumentAsync(It.IsAny<Document>(), It.IsAny<Stream>(), cancellationToken))
                    .Returns((Document document, Stream _, CancellationToken _) =>
                    {
                        document.Hash = documentHash;
                        storedDocument = document;

                        return ValueTask.FromResult(document);
                    });

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddSignatureIdentityAsync(It.IsAny<SignatureIdentity>(), cancellationToken))
                    .Returns((SignatureIdentity signatureIdentity, CancellationToken _) =>
                    {
                        savedSignature = signatureIdentity;

                        return ValueTask.FromResult(signatureIdentity);
                    });

            this.signaryxBrokerMock.Setup(broker =>
                broker.ApproveDocumentAsync(
                    It.IsAny<Approval>(), It.IsAny<PdfStamp>(), It.IsAny<Guid>(), cancellationToken))
                        .ReturnsAsync(approvedDocument);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentContentAsync(approvedDocument, cancellationToken))
                    .ReturnsAsync(new MemoryStream(approvedContent));

            // when
            ApprovedDocumentView actualApprovedDocumentView =
                await this.approvalViewService.ApproveDocumentAsync(inputApprovalView, cancellationToken);

            // then
            actualApprovedDocumentView.Should().BeEquivalentTo(expectedApprovedDocumentView);
            savedSignature.Image.Should().Equal(inputApprovalView.SignatureImage);
            savedSignature.UserId.Should().Be(inputApprovalView.ApproverId);

            this.signaryxBrokerMock.Verify(broker =>
                broker.ApproveDocumentAsync(
                    It.Is<Approval>(approval =>
                        approval.DocumentId == storedDocument.Id
                            && approval.DocumentHash == documentHash
                            && approval.SignatureIdentityId == savedSignature.Id
                            && approval.ApproverId == inputApprovalView.ApproverId),
                    It.Is<PdfStamp>(stamp =>
                        stamp.PageNumber == inputApprovalView.PageNumber
                            && stamp.Left == inputApprovalView.Left
                            && stamp.Top == inputApprovalView.Top),
                    It.IsAny<Guid>(),
                    cancellationToken),
                        Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
