// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Stampings
{
    public partial class StampingOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnStampApprovedIfApprovalIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval nullApproval = null;
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();

            var nullStampingOrchestrationException =
                new NullStampingOrchestrationException(
                    message: "Approval is null.");

            var expectedStampingOrchestrationValidationException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullStampingOrchestrationException);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    nullApproval, someContent, someStamp, randomCancellationToken);

            StampingOrchestrationValidationException actualStampingOrchestrationValidationException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnStampApprovedIfContentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();
            Stream nullContent = null;
            PdfStamp someStamp = CreateRandomStamp();

            var nullStampingOrchestrationException =
                new NullStampingOrchestrationException(
                    message: "PDF content is null.");

            var expectedStampingOrchestrationValidationException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullStampingOrchestrationException);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    someApproval, nullContent, someStamp, randomCancellationToken);

            StampingOrchestrationValidationException actualStampingOrchestrationValidationException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnStampApprovedIfStampIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();
            Stream someContent = CreateRandomStream();
            PdfStamp nullStamp = null;

            var nullStampingOrchestrationException =
                new NullStampingOrchestrationException(
                    message: "PDF stamp is null.");

            var expectedStampingOrchestrationValidationException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullStampingOrchestrationException);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    someApproval, someContent, nullStamp, randomCancellationToken);

            StampingOrchestrationValidationException actualStampingOrchestrationValidationException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnStampApprovedIfApproverIsNotSignerAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Approval invalidApproval = CreateRandomApproval();
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();

            SignatureIdentity retrievedSignatureIdentity =
                CreateActiveSignatureIdentity(invalidApproval, randomDateTimeOffset);

            retrievedSignatureIdentity.TenantId = Guid.NewGuid();
            retrievedSignatureIdentity.UserId = Guid.NewGuid().ToString();

            var invalidStampingOrchestrationException =
                new InvalidStampingOrchestrationException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidStampingOrchestrationException.AddData(
                key: nameof(Approval.TenantId),
                values: "Signature belongs to another tenant");

            invalidStampingOrchestrationException.AddData(
                key: nameof(Approval.ApproverId),
                values: "Approver does not own the signature");

            var expectedStampingOrchestrationValidationException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidStampingOrchestrationException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    invalidApproval.SignatureIdentityId, randomCancellationToken))
                        .ReturnsAsync(retrievedSignatureIdentity);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    invalidApproval, someContent, someStamp, randomCancellationToken);

            StampingOrchestrationValidationException actualStampingOrchestrationValidationException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationValidationException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    invalidApproval.SignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(1, null, "Signature is not effective yet")]
        [InlineData(-1, 0, "Signature is revoked")]
        [InlineData(-1, -1, "Signature is revoked")]
        public async Task ShouldThrowValidationExceptionOnStampApprovedIfSignatureIsNotActiveAndLogItAsync(
            int effectiveInSeconds,
            int? revokedInSeconds,
            string message)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Approval invalidApproval = CreateRandomApproval();
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();

            SignatureIdentity retrievedSignatureIdentity =
                CreateActiveSignatureIdentity(invalidApproval, randomDateTimeOffset);

            retrievedSignatureIdentity.EffectiveDate = randomDateTimeOffset.AddSeconds(effectiveInSeconds);

            retrievedSignatureIdentity.RevokedDate =
                revokedInSeconds is null ? null : randomDateTimeOffset.AddSeconds(revokedInSeconds.Value);

            var invalidStampingOrchestrationException =
                new InvalidStampingOrchestrationException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidStampingOrchestrationException.AddData(
                key: nameof(Approval.SignatureIdentityId),
                values: message);

            var expectedStampingOrchestrationValidationException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidStampingOrchestrationException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    invalidApproval.SignatureIdentityId, randomCancellationToken))
                        .ReturnsAsync(retrievedSignatureIdentity);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    invalidApproval, someContent, someStamp, randomCancellationToken);

            StampingOrchestrationValidationException actualStampingOrchestrationValidationException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationValidationException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    invalidApproval.SignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ApprovalChanges), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnStampApprovedIfApprovedDifferentlyAndLogItAsync(
            Action<Approval> changeApproval)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Approval invalidApproval = CreateRandomApproval();
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();

            SignatureIdentity retrievedSignatureIdentity =
                CreateActiveSignatureIdentity(invalidApproval, randomDateTimeOffset);

            Approval existingApproval = invalidApproval.DeepClone();
            changeApproval(existingApproval);

            var invalidStampingOrchestrationException =
                new InvalidStampingOrchestrationException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidStampingOrchestrationException.AddData(
                key: nameof(Approval.DocumentId),
                values: "Document is already approved with other details");

            var expectedStampingOrchestrationValidationException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidStampingOrchestrationException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    invalidApproval.SignatureIdentityId, randomCancellationToken))
                        .ReturnsAsync(retrievedSignatureIdentity);

            this.approvalServiceMock.Setup(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    invalidApproval.DocumentId, randomCancellationToken))
                        .ReturnsAsync([existingApproval]);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    invalidApproval, someContent, someStamp, randomCancellationToken);

            StampingOrchestrationValidationException actualStampingOrchestrationValidationException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationValidationException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    invalidApproval.SignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.approvalServiceMock.Verify(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    invalidApproval.DocumentId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        public static TheoryData<Action<Approval>> ApprovalChanges()
        {
            return new TheoryData<Action<Approval>>
            {
                approval => approval.TenantId = Guid.NewGuid(),
                approval => approval.DocumentHash = GetRandomString(),
                approval => approval.SignatureIdentityId = Guid.NewGuid(),
                approval => approval.ApproverId = Guid.NewGuid().ToString()
            };
        }
    }
}
