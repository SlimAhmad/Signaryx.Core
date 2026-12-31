// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Managements.ApprovedSignings
{
    public partial class ApprovedSigningManagementServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveAndSendIfApprovedSigningIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ApprovedSigning nullApprovedSigning = null;

            var nullApprovedSigningManagementException =
                new NullApprovedSigningManagementException(
                    message: "Approved signing is null.");

            var expectedException =
                new ApprovedSigningManagementValidationException(
                    message: "Approved signing management validation error occurred, fix the errors and try again.",
                    innerException: nullApprovedSigningManagementException);

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningManagementService.ApproveAndSendDocumentAsync(
                    nullApprovedSigning, randomCancellationToken);

            ApprovedSigningManagementValidationException actualException =
                await Assert.ThrowsAsync<ApprovedSigningManagementValidationException>(
                    approveAndSendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(MissingParts), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnApproveAndSendIfPartIsNullAndLogItAsync(
            string partName,
            Action<ApprovedSigning> removePart)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ApprovedSigning someApprovedSigning = CreateRandomApprovedSigning();
            removePart(someApprovedSigning);

            var nullApprovedSigningManagementException =
                new NullApprovedSigningManagementException(
                    message: $"{partName} is null.");

            var expectedException =
                new ApprovedSigningManagementValidationException(
                    message: "Approved signing management validation error occurred, fix the errors and try again.",
                    innerException: nullApprovedSigningManagementException);

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningManagementService.ApproveAndSendDocumentAsync(
                    someApprovedSigning, randomCancellationToken);

            ApprovedSigningManagementValidationException actualException =
                await Assert.ThrowsAsync<ApprovedSigningManagementValidationException>(
                    approveAndSendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveAndSendIfIdsAreInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ApprovedSigning invalidApprovedSigning = CreateRandomApprovedSigning();
            invalidApprovedSigning.SigningSession.DocumentId = Guid.Empty;
            invalidApprovedSigning.SigningSession.TenantId = Guid.NewGuid();

            var invalidApprovedSigningManagementException =
                new InvalidApprovedSigningManagementException(
                    message: "Approved signing is invalid, fix the errors and try again.");

            invalidApprovedSigningManagementException.AddData(
                key: nameof(SigningSession.DocumentId),
                values: "Required");

            invalidApprovedSigningManagementException.AddData(
                key: nameof(SigningSession.TenantId),
                values: "Does not match the approval");

            var expectedException =
                new ApprovedSigningManagementValidationException(
                    message: "Approved signing management validation error occurred, fix the errors and try again.",
                    innerException: invalidApprovedSigningManagementException);

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningManagementService.ApproveAndSendDocumentAsync(
                    invalidApprovedSigning, randomCancellationToken);

            ApprovedSigningManagementValidationException actualException =
                await Assert.ThrowsAsync<ApprovedSigningManagementValidationException>(
                    approveAndSendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnApproveAndSendIfStampedIdIsNotNewAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ApprovedSigning invalidApprovedSigning = CreateRandomApprovedSigning();

            invalidApprovedSigning.SigningSession.DocumentId =
                invalidApprovedSigning.Approval.DocumentId;

            var invalidApprovedSigningManagementException =
                new InvalidApprovedSigningManagementException(
                    message: "Approved signing is invalid, fix the errors and try again.");

            invalidApprovedSigningManagementException.AddData(
                key: nameof(SigningSession.DocumentId),
                values: "Must be a new id for the stamped document");

            var expectedException =
                new ApprovedSigningManagementValidationException(
                    message: "Approved signing management validation error occurred, fix the errors and try again.",
                    innerException: invalidApprovedSigningManagementException);

            // when
            ValueTask<SigningSession> approveAndSendDocumentTask =
                this.approvedSigningManagementService.ApproveAndSendDocumentAsync(
                    invalidApprovedSigning, randomCancellationToken);

            ApprovedSigningManagementValidationException actualException =
                await Assert.ThrowsAsync<ApprovedSigningManagementValidationException>(
                    approveAndSendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        public static TheoryData<string, Action<ApprovedSigning>> MissingParts()
        {
            return new TheoryData<string, Action<ApprovedSigning>>
            {
                { "Approval", approvedSigning => approvedSigning.Approval = null },
                { "PDF stamp", approvedSigning => approvedSigning.Stamp = null },
                { "Signing session", approvedSigning => approvedSigning.SigningSession = null },
                { "Participants", approvedSigning => approvedSigning.Participants = null },
                { "Signature fields", approvedSigning => approvedSigning.SignatureFields = null }
            };
        }
    }
}
