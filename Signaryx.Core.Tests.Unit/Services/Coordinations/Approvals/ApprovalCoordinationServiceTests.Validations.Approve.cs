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

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.Approvals
{
    public partial class ApprovalCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveIfApprovalIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval nullApproval = null;
            PdfStamp someStamp = CreateRandomStamp();
            Guid someStampedDocumentId = Guid.NewGuid();

            var nullApprovalCoordinationException =
                new NullApprovalCoordinationException(
                    message: "Approval is null.");

            var expectedException =
                new ApprovalCoordinationValidationException(
                    message: "Approval coordination validation error occurred, fix the errors and try again.",
                    innerException: nullApprovalCoordinationException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    nullApproval, someStamp, someStampedDocumentId, randomCancellationToken);

            ApprovalCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationValidationException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveIfStampIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval(CreateRandomDocument());
            PdfStamp nullStamp = null;
            Guid someStampedDocumentId = Guid.NewGuid();

            var nullApprovalCoordinationException =
                new NullApprovalCoordinationException(
                    message: "PDF stamp is null.");

            var expectedException =
                new ApprovalCoordinationValidationException(
                    message: "Approval coordination validation error occurred, fix the errors and try again.",
                    innerException: nullApprovalCoordinationException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    someApproval, nullStamp, someStampedDocumentId, randomCancellationToken);

            ApprovalCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationValidationException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveIfStampedDocumentIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval(CreateRandomDocument());
            PdfStamp someStamp = CreateRandomStamp();
            Guid invalidStampedDocumentId = Guid.Empty;

            var invalidApprovalCoordinationException =
                new InvalidApprovalCoordinationException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidApprovalCoordinationException.AddData(
                key: "stampedDocumentId",
                values: "Required");

            var expectedException =
                new ApprovalCoordinationValidationException(
                    message: "Approval coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidApprovalCoordinationException);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    someApproval, someStamp, invalidStampedDocumentId, randomCancellationToken);

            ApprovalCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationValidationException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveIfDocumentIsNotTheOneApprovedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document retrievedDocument = CreateRandomDocument();
            Approval someApproval = CreateRandomApproval(retrievedDocument);
            someApproval.TenantId = Guid.NewGuid();
            someApproval.DocumentHash = GetRandomString();
            PdfStamp someStamp = CreateRandomStamp();
            Guid someStampedDocumentId = Guid.NewGuid();

            var invalidApprovalCoordinationException =
                new InvalidApprovalCoordinationException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidApprovalCoordinationException.AddData(
                key: nameof(Approval.TenantId),
                values: "Document belongs to another tenant");

            invalidApprovalCoordinationException.AddData(
                key: nameof(Approval.DocumentHash),
                values: "Does not match the document");

            var expectedException =
                new ApprovalCoordinationValidationException(
                    message: "Approval coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidApprovalCoordinationException);

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, randomCancellationToken);

            ApprovalCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationValidationException>(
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
        public async Task ShouldThrowValidationExceptionOnApproveIfDocumentIsOutdatedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document retrievedDocument = CreateRandomDocument();
            Approval someApproval = CreateRandomApproval(retrievedDocument);
            Document newerDocument = CreateRandomDocument();
            newerDocument.Version = retrievedDocument.Version + 1;
            List<Document> retrievedDocuments = [retrievedDocument, newerDocument];
            PdfStamp someStamp = CreateRandomStamp();
            Guid someStampedDocumentId = Guid.NewGuid();

            var invalidApprovalCoordinationException =
                new InvalidApprovalCoordinationException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidApprovalCoordinationException.AddData(
                key: nameof(Approval.DocumentId),
                values: "Document has a newer version");

            var expectedException =
                new ApprovalCoordinationValidationException(
                    message: "Approval coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidApprovalCoordinationException);

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                        .ReturnsAsync(retrievedDocuments);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    someApproval, someStamp, someStampedDocumentId, randomCancellationToken);

            ApprovalCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationValidationException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(NotStampedVersions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnApproveIfStampedIdBelongsToOtherVersionAndLogItAsync(
            Action<Document> changeDocument)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document retrievedDocument = CreateRandomDocument();
            Approval someApproval = CreateRandomApproval(retrievedDocument);
            PdfStamp someStamp = CreateRandomStamp();
            Document otherDocument = CreateRandomDocument();
            otherDocument.Version = retrievedDocument.Version + 1;
            otherDocument.SigningSessionId = null;
            changeDocument(otherDocument);

            var invalidApprovalCoordinationException =
                new InvalidApprovalCoordinationException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidApprovalCoordinationException.AddData(
                key: nameof(Approval.DocumentId),
                values: "Document has a newer version");

            var expectedException =
                new ApprovalCoordinationValidationException(
                    message: "Approval coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidApprovalCoordinationException);

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken))
                        .ReturnsAsync([retrievedDocument, otherDocument]);

            // when
            ValueTask<Document> approveDocumentTask =
                this.approvalCoordinationService.ApproveDocumentAsync(
                    someApproval, someStamp, otherDocument.Id, randomCancellationToken);

            ApprovalCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ApprovalCoordinationValidationException>(
                    approveDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someApproval.DocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    retrievedDocument.OriginalDocumentId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        // Neither a signed document nor a later version is the stamped version of the approved one.
        public static TheoryData<Action<Document>> NotStampedVersions()
        {
            return new TheoryData<Action<Document>>
            {
                document => document.SigningSessionId = Guid.NewGuid(),
                document => document.Version++
            };
        }
    }
}
