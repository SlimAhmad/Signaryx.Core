// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.Approvals
{
    public partial class ApprovalCoordinationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnApproveIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval(CreateRandomDocument());
            PdfStamp someStamp = CreateRandomStamp();
            Guid someStampedDocumentId = Guid.NewGuid();

            var expectedException =
                new ApprovalCoordinationDependencyValidationException(
                    message: "Approval coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, randomCancellationToken);

            ApprovalCoordinationDependencyValidationException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationDependencyValidationException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnApproveIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval(CreateRandomDocument());
            PdfStamp someStamp = CreateRandomStamp();
            Guid someStampedDocumentId = Guid.NewGuid();

            var expectedException =
                new ApprovalCoordinationDependencyException(
                    message: "Approval coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, randomCancellationToken);

            ApprovalCoordinationDependencyException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationDependencyException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnApproveIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval(CreateRandomDocument());
            PdfStamp someStamp = CreateRandomStamp();
            Guid someStampedDocumentId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedApprovalCoordinationServiceException =
                new FailedApprovalCoordinationServiceException(
                    message: "Failed approval coordination service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new ApprovalCoordinationServiceException(
                    message: "Approval coordination service error occurred, contact support.",
                    innerException: failedApprovalCoordinationServiceException);

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, randomCancellationToken);

            ApprovalCoordinationServiceException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationServiceException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnApproveIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Approval someApproval = CreateRandomApproval(CreateRandomDocument());
            PdfStamp someStamp = CreateRandomStamp();
            Guid someStampedDocumentId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnApproveIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Approval someApproval = CreateRandomApproval(CreateRandomDocument());
            PdfStamp someStamp = CreateRandomStamp();
            Guid someStampedDocumentId = Guid.NewGuid();

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                approveDocumentTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
