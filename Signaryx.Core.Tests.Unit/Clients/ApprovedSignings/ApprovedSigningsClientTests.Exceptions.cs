// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Clients.ApprovedSignings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.ApprovedSignings
{
    public partial class ApprovedSigningsClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnApproveAndSendIfRequestIsInvalidAsync(
            Xeption validationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someApprovedSigning = new ApprovedSigning();

            var expectedException =
                new ApprovedSigningClientValidationException(
                    message: "Approved signing client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.approvedSigningManagementServiceMock.Setup(service =>
                service.ApproveAndSendDocumentAsync(
                    someApprovedSigning, randomCancellationToken))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningsClient.ApproveAndSendDocumentAsync(
                    someApprovedSigning, randomCancellationToken);

            ApprovedSigningClientValidationException actualException =
                await Assert.ThrowsAsync<ApprovedSigningClientValidationException>(
                    approveAndSendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnApproveAndSendIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someApprovedSigning = new ApprovedSigning();

            var expectedException =
                new ApprovedSigningClientDependencyException(
                    message: "Approved signing client dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.approvedSigningManagementServiceMock.Setup(service =>
                service.ApproveAndSendDocumentAsync(
                    someApprovedSigning, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningsClient.ApproveAndSendDocumentAsync(
                    someApprovedSigning, randomCancellationToken);

            ApprovedSigningClientDependencyException actualException =
                await Assert.ThrowsAsync<ApprovedSigningClientDependencyException>(
                    approveAndSendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnApproveAndSendIfExceptionOccursAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someApprovedSigning = new ApprovedSigning();
            var serviceException = new Exception(message: GetRandomString());

            var failedApprovedSigningClientServiceException =
                new FailedApprovedSigningClientServiceException(
                    message: "Failed approved signing client service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new ApprovedSigningClientServiceException(
                    message: "Approved signing client service error occurred, contact support.",
                    innerException: failedApprovedSigningClientServiceException);

            this.approvedSigningManagementServiceMock.Setup(service =>
                service.ApproveAndSendDocumentAsync(
                    someApprovedSigning, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningsClient.ApproveAndSendDocumentAsync(
                    someApprovedSigning, randomCancellationToken);

            ApprovedSigningClientServiceException actualException =
                await Assert.ThrowsAsync<ApprovedSigningClientServiceException>(
                    approveAndSendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnApproveAndSendIfCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            var someApprovedSigning = new ApprovedSigning();
            var expectedException = new OperationCanceledException();

            this.approvedSigningManagementServiceMock.Setup(service =>
                service.ApproveAndSendDocumentAsync(
                    someApprovedSigning, canceledToken))
                        .ThrowsAsync(expectedException);

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningsClient.ApproveAndSendDocumentAsync(
                    someApprovedSigning, canceledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    approveAndSendDocumentTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);
        }
    }
}
