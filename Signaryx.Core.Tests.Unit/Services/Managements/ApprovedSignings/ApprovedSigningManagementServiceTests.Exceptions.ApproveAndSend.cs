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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Managements.ApprovedSignings
{
    public partial class ApprovedSigningManagementServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnApproveAndSendIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ApprovedSigning someApprovedSigning = CreateRandomApprovedSigning();

            var expectedException =
                new ApprovedSigningManagementDependencyValidationException(
                    message: "Approved signing management dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyException.InnerException as Xeption);

            this.approvalCoordinationServiceMock.Setup(service =>
                service.ApproveDocumentAsync(
                    someApprovedSigning.Approval,
                    someApprovedSigning.Stamp,
                    someApprovedSigning.SigningSession.DocumentId,
                    randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningManagementService.ApproveAndSendDocumentAsync(
                    someApprovedSigning, randomCancellationToken);

            ApprovedSigningManagementDependencyValidationException actualException =
                await Assert.ThrowsAsync<ApprovedSigningManagementDependencyValidationException>(
                    approveAndSendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.approvalCoordinationServiceMock.Verify(service =>
                service.ApproveDocumentAsync(
                    someApprovedSigning.Approval,
                    someApprovedSigning.Stamp,
                    someApprovedSigning.SigningSession.DocumentId,
                    randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnApproveAndSendIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ApprovedSigning someApprovedSigning = CreateRandomApprovedSigning();

            var expectedException =
                new ApprovedSigningManagementDependencyException(
                    message: "Approved signing management dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.approvalCoordinationServiceMock.Setup(service =>
                service.ApproveDocumentAsync(
                    someApprovedSigning.Approval,
                    someApprovedSigning.Stamp,
                    someApprovedSigning.SigningSession.DocumentId,
                    randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningManagementService.ApproveAndSendDocumentAsync(
                    someApprovedSigning, randomCancellationToken);

            ApprovedSigningManagementDependencyException actualException =
                await Assert.ThrowsAsync<ApprovedSigningManagementDependencyException>(
                    approveAndSendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.approvalCoordinationServiceMock.Verify(service =>
                service.ApproveDocumentAsync(
                    someApprovedSigning.Approval,
                    someApprovedSigning.Stamp,
                    someApprovedSigning.SigningSession.DocumentId,
                    randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnApproveAndSendIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ApprovedSigning someApprovedSigning = CreateRandomApprovedSigning();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedApprovedSigningManagementServiceException =
                new FailedApprovedSigningManagementServiceException(
                    message: "Failed approved signing management service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new ApprovedSigningManagementServiceException(
                    message: "Approved signing management service error occurred, contact support.",
                    innerException: failedApprovedSigningManagementServiceException);

            this.approvalCoordinationServiceMock.Setup(service =>
                service.ApproveDocumentAsync(
                    someApprovedSigning.Approval,
                    someApprovedSigning.Stamp,
                    someApprovedSigning.SigningSession.DocumentId,
                    randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningManagementService.ApproveAndSendDocumentAsync(
                    someApprovedSigning, randomCancellationToken);

            ApprovedSigningManagementServiceException actualException =
                await Assert.ThrowsAsync<ApprovedSigningManagementServiceException>(
                    approveAndSendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.approvalCoordinationServiceMock.Verify(service =>
                service.ApproveDocumentAsync(
                    someApprovedSigning.Approval,
                    someApprovedSigning.Stamp,
                    someApprovedSigning.SigningSession.DocumentId,
                    randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnApproveAndSendIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            ApprovedSigning someApprovedSigning = CreateRandomApprovedSigning();
            var expectedException = new OperationCanceledException();

            this.approvalCoordinationServiceMock.Setup(service =>
                service.ApproveDocumentAsync(
                    someApprovedSigning.Approval,
                    someApprovedSigning.Stamp,
                    someApprovedSigning.SigningSession.DocumentId,
                    inputCancellationToken))
                        .Callback(cancellationTokenSource.Cancel)
                        .ThrowsAsync(expectedException);

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningManagementService.ApproveAndSendDocumentAsync(
                    someApprovedSigning, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    approveAndSendDocumentTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.approvalCoordinationServiceMock.Verify(service =>
                service.ApproveDocumentAsync(
                    someApprovedSigning.Approval,
                    someApprovedSigning.Stamp,
                    someApprovedSigning.SigningSession.DocumentId,
                    inputCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnApproveAndSendIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            ApprovedSigning someApprovedSigning = CreateRandomApprovedSigning();

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningManagementService.ApproveAndSendDocumentAsync(
                    someApprovedSigning, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                approveAndSendDocumentTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
