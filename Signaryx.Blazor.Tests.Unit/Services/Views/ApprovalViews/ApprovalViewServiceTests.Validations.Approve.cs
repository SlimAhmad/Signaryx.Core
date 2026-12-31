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
using Signaryx.Blazor.Models.Views.ApprovalViews;
using Signaryx.Blazor.Models.Views.ApprovalViews.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.ApprovalViews
{
    public partial class ApprovalViewServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveIfApprovalViewIsNullAndLogItAsync()
        {
            // given
            var invalidApprovalViewException = new InvalidApprovalViewException(message: "Approval is null.");

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.approvalViewService.ApproveDocumentAsync(approvalView: null, cancellationToken),
                invalidApprovalViewException);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfApprovalViewIsInvalidAndLogItAsync()
        {
            // given
            var invalidApprovalView = new ApprovalView();

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.approvalViewService.RetrieveDocumentAsync(invalidApprovalView, cancellationToken),
                CreateInvalidException(
                    (nameof(ApprovalView.TenantId), "Required"),
                    (nameof(ApprovalView.DocumentId), "Required")));

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveIfApprovalViewIsInvalidAndLogItAsync()
        {
            // given
            var invalidApprovalView = new ApprovalView
            {
                TenantId = Guid.NewGuid(),
                DocumentId = Guid.NewGuid()
            };

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.approvalViewService.ApproveDocumentAsync(invalidApprovalView, cancellationToken),
                CreateInvalidException(
                    (nameof(ApprovalView.SignatureIdentityId), "Required"),
                    (nameof(ApprovalView.ApproverId), "Required"),
                    ("Signature", "Click the page where the signature goes")));

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveIfDocumentBelongsToAnotherTenantAndLogItAsync()
        {
            // given
            ApprovalView inputApprovalView = CreateApprovalView();
            Document document = SetupDocument(inputApprovalView, content: []);
            document.TenantId = Guid.NewGuid();

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.approvalViewService.ApproveDocumentAsync(inputApprovalView, cancellationToken),
                new InvalidApprovalViewException(message: "Document is not found."));

            this.signaryxBrokerMock.Verify(broker =>
                broker.ApproveDocumentAsync(
                    It.IsAny<Approval>(), It.IsAny<PdfStamp>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                        Times.Never);
        }

        private static InvalidApprovalViewException CreateInvalidException(params (string Key, string Reason)[] errors)
        {
            var invalidApprovalViewException =
                new InvalidApprovalViewException(message: "Approval is invalid, fix the errors and try again.");

            foreach ((string key, string reason) in errors)
            {
                invalidApprovalViewException.UpsertDataList(key, reason);
            }

            return invalidApprovalViewException;
        }

        private async Task VerifyIsRefusedAsync(
            Func<CancellationToken, Task> action,
            InvalidApprovalViewException innerException)
        {
            var expectedApprovalViewValidationException =
                new ApprovalViewValidationException(
                    message: "Approval view validation error occurred, fix the errors and try again.",
                    innerException: innerException);

            ApprovalViewValidationException actualApprovalViewValidationException =
                await Assert.ThrowsAsync<ApprovalViewValidationException>(
                    () => action(TestContext.Current.CancellationToken));

            actualApprovalViewValidationException.SameExceptionAs(expectedApprovalViewValidationException)
                .Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedApprovalViewValidationException))),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
