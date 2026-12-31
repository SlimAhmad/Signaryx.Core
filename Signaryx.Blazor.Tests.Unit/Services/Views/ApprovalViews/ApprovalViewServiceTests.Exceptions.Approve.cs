// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.ApprovalViews;
using Signaryx.Blazor.Models.Views.ApprovalViews.Exceptions;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.ApprovalViews
{
    public partial class ApprovalViewServiceTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnApproveIfClientRefusesAndLogItAsync(
            Xeption validationException)
        {
            // given
            ApprovalView someApprovalView = CreateApprovalView();

            var expectedApprovalViewValidationException =
                new ApprovalViewValidationException(
                    message: "Approval view validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<ApprovalDocumentView> approveDocumentTask =
                this.approvalViewService.ApproveDocumentAsync(
                    someApprovalView, TestContext.Current.CancellationToken);

            ApprovalViewValidationException actualApprovalViewValidationException =
                await Assert.ThrowsAsync<ApprovalViewValidationException>(approveDocumentTask.AsTask);

            // then
            actualApprovalViewValidationException.SameExceptionAs(expectedApprovalViewValidationException)
                .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedApprovalViewValidationException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnApproveIfClientFailsAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            ApprovalView someApprovalView = CreateApprovalView();

            var expectedApprovalViewDependencyException =
                new ApprovalViewDependencyException(
                    message: "Approval view dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<ApprovalDocumentView> approveDocumentTask =
                this.approvalViewService.ApproveDocumentAsync(
                    someApprovalView, TestContext.Current.CancellationToken);

            ApprovalViewDependencyException actualApprovalViewDependencyException =
                await Assert.ThrowsAsync<ApprovalViewDependencyException>(approveDocumentTask.AsTask);

            // then
            actualApprovalViewDependencyException.SameExceptionAs(expectedApprovalViewDependencyException)
                .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedApprovalViewDependencyException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnApproveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            ApprovalView someApprovalView = CreateApprovalView();
            var serviceException = new Exception(GetRandomString());

            var failedApprovalViewServiceException =
                new FailedApprovalViewServiceException(
                    message: "Failed approval view service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedApprovalViewServiceException =
                new ApprovalViewServiceException(
                    message: "Approval view service error occurred, contact support.",
                    innerException: failedApprovalViewServiceException);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<ApprovalDocumentView> approveDocumentTask =
                this.approvalViewService.ApproveDocumentAsync(
                    someApprovalView, TestContext.Current.CancellationToken);

            ApprovalViewServiceException actualApprovalViewServiceException =
                await Assert.ThrowsAsync<ApprovalViewServiceException>(approveDocumentTask.AsTask);

            // then
            actualApprovalViewServiceException.SameExceptionAs(expectedApprovalViewServiceException)
                .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedApprovalViewServiceException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnApproveIfCancellationIsRequestedAsync()
        {
            // given
            ApprovalView someApprovalView = CreateApprovalView();
            using var cancellationTokenSource = new CancellationTokenSource();
            await cancellationTokenSource.CancelAsync();

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new OperationCanceledException());

            // when
            ValueTask<ApprovalDocumentView> approveDocumentTask =
                this.approvalViewService.ApproveDocumentAsync(someApprovalView, cancellationTokenSource.Token);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(approveDocumentTask.AsTask);
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
