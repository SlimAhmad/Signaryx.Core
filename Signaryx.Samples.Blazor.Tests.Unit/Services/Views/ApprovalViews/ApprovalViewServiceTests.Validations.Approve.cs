// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Samples.Blazor.Models.Views.ApprovalViews;
using Signaryx.Samples.Blazor.Models.Views.ApprovalViews.Exceptions;
using Xeptions;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.ApprovalViews
{
    public partial class ApprovalViewServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveIfApprovalViewIsNullAndLogItAsync()
        {
            // given
            var invalidApprovalViewException = new InvalidApprovalViewException(message: "Approval is null.");

            // when, then
            await VerifyApproveIsRefusedAsync(approvalView: null, invalidApprovalViewException);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveIfApprovalViewIsInvalidAndLogItAsync()
        {
            // given
            var invalidApprovalView = new ApprovalView();

            var invalidApprovalViewException =
                new InvalidApprovalViewException(message: "Approval is invalid, fix the errors and try again.");

            invalidApprovalViewException.UpsertDataList(nameof(ApprovalView.Content), "Choose a PDF");
            invalidApprovalViewException.UpsertDataList(nameof(ApprovalView.ApproverName), "Required");

            invalidApprovalViewException.UpsertDataList(
                nameof(ApprovalView.SignatureImage), "Draw, type or upload a signature");

            invalidApprovalViewException.UpsertDataList(
                nameof(ApprovalView.PageNumber), "Click the page where the signature goes");

            // when, then
            await VerifyApproveIsRefusedAsync(invalidApprovalView, invalidApprovalViewException);
        }

        private async Task VerifyApproveIsRefusedAsync(
            ApprovalView approvalView,
            InvalidApprovalViewException innerException)
        {
            var expectedApprovalViewValidationException =
                new ApprovalViewValidationException(
                    message: "Approval view validation error occurred, fix the errors and try again.",
                    innerException: innerException);

            ValueTask<ApprovedDocumentView> approveDocumentTask =
                this.approvalViewService.ApproveDocumentAsync(
                    approvalView, TestContext.Current.CancellationToken);

            ApprovalViewValidationException actualApprovalViewValidationException =
                await Assert.ThrowsAsync<ApprovalViewValidationException>(approveDocumentTask.AsTask);

            actualApprovalViewValidationException.SameExceptionAs(expectedApprovalViewValidationException)
                .Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedApprovalViewValidationException))),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.identifierBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
        }
    }
}
