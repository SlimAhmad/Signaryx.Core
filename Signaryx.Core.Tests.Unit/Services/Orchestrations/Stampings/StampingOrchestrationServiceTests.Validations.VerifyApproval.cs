// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Stampings
{
    public partial class StampingOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnVerifyApprovalIfApprovalIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval nullApproval = null;

            var nullStampingOrchestrationException =
                new NullStampingOrchestrationException(
                    message: "Approval is null.");

            var expectedException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullStampingOrchestrationException);

            // when
            ValueTask<Approval> verifyApprovalTask =
                this.stampingOrchestrationService.VerifyApprovalAsync(
                    nullApproval, randomCancellationToken);

            StampingOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
                    verifyApprovalTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnVerifyApprovalIfDocumentIsNotApprovedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();

            var invalidStampingOrchestrationException =
                new InvalidStampingOrchestrationException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidStampingOrchestrationException.AddData(
                key: nameof(Approval.DocumentId),
                values: "Document is not approved");

            var expectedException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidStampingOrchestrationException);

            this.approvalServiceMock.Setup(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    someApproval.DocumentId, randomCancellationToken))
                        .ReturnsAsync([]);

            // when
            ValueTask<Approval> verifyApprovalTask =
                this.stampingOrchestrationService.VerifyApprovalAsync(
                    someApproval, randomCancellationToken);

            StampingOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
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
        [MemberData(nameof(ApprovalChanges), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnVerifyApprovalIfApprovedDifferentlyAndLogItAsync(
            Action<Approval> changeApproval)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();
            Approval recordedApproval = someApproval.DeepClone();
            changeApproval(recordedApproval);

            var invalidStampingOrchestrationException =
                new InvalidStampingOrchestrationException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidStampingOrchestrationException.AddData(
                key: nameof(Approval.DocumentId),
                values: "Document is already approved with other details");

            var expectedException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidStampingOrchestrationException);

            this.approvalServiceMock.Setup(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    someApproval.DocumentId, randomCancellationToken))
                        .ReturnsAsync([recordedApproval]);

            // when
            ValueTask<Approval> verifyApprovalTask =
                this.stampingOrchestrationService.VerifyApprovalAsync(
                    someApproval, randomCancellationToken);

            StampingOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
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
    }
}
