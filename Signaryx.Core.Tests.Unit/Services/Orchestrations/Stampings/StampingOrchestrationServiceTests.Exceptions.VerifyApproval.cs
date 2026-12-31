// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Stampings
{
    public partial class StampingOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnVerifyApprovalIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();

            var expectedException =
                new StampingOrchestrationDependencyValidationException(
                    message: "Stamping orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyException.InnerException as Xeption);

            this.approvalServiceMock.Setup(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    someApproval.DocumentId, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<Approval> verifyApprovalTask =
                this.stampingOrchestrationService.VerifyApprovalAsync(
                    someApproval, randomCancellationToken);

            StampingOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<StampingOrchestrationDependencyValidationException>(
                    verifyApprovalTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.approvalServiceMock.Verify(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    someApproval.DocumentId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnVerifyApprovalIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();

            var expectedException =
                new StampingOrchestrationDependencyException(
                    message: "Stamping orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.approvalServiceMock.Setup(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    someApproval.DocumentId, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<Approval> verifyApprovalTask =
                this.stampingOrchestrationService.VerifyApprovalAsync(
                    someApproval, randomCancellationToken);

            StampingOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<StampingOrchestrationDependencyException>(
                    verifyApprovalTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.approvalServiceMock.Verify(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    someApproval.DocumentId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnVerifyApprovalIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();
            var serviceException = new Exception(message: GetRandomString());

            var failedStampingOrchestrationServiceException =
                new FailedStampingOrchestrationServiceException(
                    message: "Failed stamping orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new StampingOrchestrationServiceException(
                    message: "Stamping orchestration service error occurred, contact support.",
                    innerException: failedStampingOrchestrationServiceException);

            this.approvalServiceMock.Setup(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    someApproval.DocumentId, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<Approval> verifyApprovalTask =
                this.stampingOrchestrationService.VerifyApprovalAsync(
                    someApproval, randomCancellationToken);

            StampingOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<StampingOrchestrationServiceException>(
                    verifyApprovalTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.approvalServiceMock.Verify(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    someApproval.DocumentId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnVerifyApprovalIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Approval someApproval = CreateRandomApproval();

            // when
            ValueTask<Approval> verifyApprovalTask =
                this.stampingOrchestrationService.VerifyApprovalAsync(
                    someApproval, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                verifyApprovalTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
