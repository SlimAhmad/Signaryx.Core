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
using Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.Approvals
{
    public partial class ApprovalCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveIfApprovalIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval nullApproval = null;
            PdfStamp someStamp = CreateRandomStamp();
            Guid someStampedDocumentId = Guid.NewGuid();

            var nullApprovalCoordinationException =
                new NullApprovalCoordinationException(
                    message: "Approval is null.");

            var expectedException =
                new ApprovalCoordinationValidationException(
                    message: "Approval coordination validation error occurred, fix the errors and try again.",
                    innerException: nullApprovalCoordinationException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    nullApproval, someStamp, someStampedDocumentId, randomCancellationToken);

            ApprovalCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationValidationException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveIfStampIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval(CreateRandomDocument());
            PdfStamp nullStamp = null;
            Guid someStampedDocumentId = Guid.NewGuid();

            var nullApprovalCoordinationException =
                new NullApprovalCoordinationException(
                    message: "PDF stamp is null.");

            var expectedException =
                new ApprovalCoordinationValidationException(
                    message: "Approval coordination validation error occurred, fix the errors and try again.",
                    innerException: nullApprovalCoordinationException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    someApproval, nullStamp, someStampedDocumentId, randomCancellationToken);

            ApprovalCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationValidationException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveIfStampedDocumentIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval(CreateRandomDocument());
            PdfStamp someStamp = CreateRandomStamp();
            Guid invalidStampedDocumentId = Guid.Empty;

            var invalidApprovalCoordinationException =
                new InvalidApprovalCoordinationException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidApprovalCoordinationException.AddData(
                key: "stampedDocumentId",
                values: "Required");

            var expectedException =
                new ApprovalCoordinationValidationException(
                    message: "Approval coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidApprovalCoordinationException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    someApproval, someStamp, invalidStampedDocumentId, randomCancellationToken);

            ApprovalCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationValidationException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
