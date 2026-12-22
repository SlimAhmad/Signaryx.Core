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
using Signaryx.Core.Models.Clients.Approvals.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.Approvals
{
    public partial class ApprovalsClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnApproveIfRequestIsInvalidAsync(
            Xeption validationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someApproval = new Approval();
            var someStamp = new PdfStamp();
            Guid someStampedDocumentId = Guid.NewGuid();

            var expectedException =
                new ApprovalClientValidationException(
                    message: "Approval client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.approvalCoordinationServiceMock.Setup(service =>
                service.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, randomCancellationToken))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalsClient.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, randomCancellationToken);

            ApprovalClientValidationException actualException =
                await Assert.ThrowsAsync<ApprovalClientValidationException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnApproveIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someApproval = new Approval();
            var someStamp = new PdfStamp();
            Guid someStampedDocumentId = Guid.NewGuid();

            var expectedException =
                new ApprovalClientDependencyException(
                    message: "Approval client dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.approvalCoordinationServiceMock.Setup(service =>
                service.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalsClient.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, randomCancellationToken);

            ApprovalClientDependencyException actualException =
                await Assert.ThrowsAsync<ApprovalClientDependencyException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnApproveIfExceptionOccursAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someApproval = new Approval();
            var someStamp = new PdfStamp();
            Guid someStampedDocumentId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());

            var failedApprovalClientServiceException =
                new FailedApprovalClientServiceException(
                    message: "Failed approval client service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new ApprovalClientServiceException(
                    message: "Approval client service error occurred, contact support.",
                    innerException: failedApprovalClientServiceException);

            this.approvalCoordinationServiceMock.Setup(service =>
                service.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalsClient.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, randomCancellationToken);

            ApprovalClientServiceException actualException =
                await Assert.ThrowsAsync<ApprovalClientServiceException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnApproveIfCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            var someApproval = new Approval();
            var someStamp = new PdfStamp();
            Guid someStampedDocumentId = Guid.NewGuid();
            var expectedException = new OperationCanceledException();

            this.approvalCoordinationServiceMock.Setup(service =>
                service.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, canceledToken))
                        .ThrowsAsync(expectedException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalsClient.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, canceledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);
        }
    }
}
