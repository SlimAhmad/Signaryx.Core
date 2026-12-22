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
    }
}
