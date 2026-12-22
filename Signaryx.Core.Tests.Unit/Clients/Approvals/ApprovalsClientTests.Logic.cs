// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Tests.Unit.Clients.Approvals
{
    public partial class ApprovalsClientTests
    {
        [Fact]
        public async Task ShouldApproveDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputApproval = new Approval();
            var inputStamp = new PdfStamp();
            Guid inputStampedDocumentId = Guid.NewGuid();
            var expectedDocument = new Document();

            this.approvalCoordinationServiceMock.Setup(service =>
                service.ApproveDocumentAsync(
                    inputApproval, inputStamp, inputStampedDocumentId, randomCancellationToken))
                        .ReturnsAsync(expectedDocument);

            // when
            Document actualDocument =
                await this.approvalsClient.ApproveDocumentAsync(
                    inputApproval, inputStamp, inputStampedDocumentId, randomCancellationToken);

            // then
            actualDocument.Should().BeSameAs(expectedDocument);

            this.approvalCoordinationServiceMock.Verify(service =>
                service.ApproveDocumentAsync(
                    inputApproval, inputStamp, inputStampedDocumentId, randomCancellationToken),
                        Times.Once);

            this.approvalCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
