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
using Signaryx.Core.Models.Services.Managements.SigningInvitations;
using Signaryx.Core.Models.Services.Managements.SigningInvitations.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Managements.SigningInvitations
{
    public partial class SigningInvitationManagementServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfSigningInvitationIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningInvitation nullSigningInvitation = null;

            var nullSigningInvitationManagementException =
                new NullSigningInvitationManagementException(
                    message: "Signing invitation is null.");

            var expectedException =
                new SigningInvitationManagementValidationException(
                    message: "Signing invitation management validation error occurred, fix the errors and try again.",
                    innerException: nullSigningInvitationManagementException);

            // when
            ValueTask<SigningSession> sendDocumentTask =
                this.signingInvitationManagementService.SendDocumentAsync(
                    nullSigningInvitation, randomCancellationToken);

            SigningInvitationManagementValidationException actualException =
                await Assert.ThrowsAsync<SigningInvitationManagementValidationException>(
                    sendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(MissingParts), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnSendIfPartIsNullAndLogItAsync(
            string partName,
            Action<SigningInvitation> removePart)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningInvitation someSigningInvitation = CreateRandomSigningInvitation();
            removePart(someSigningInvitation);

            var nullSigningInvitationManagementException =
                new NullSigningInvitationManagementException(
                    message: $"{partName} is null.");

            var expectedException =
                new SigningInvitationManagementValidationException(
                    message: "Signing invitation management validation error occurred, fix the errors and try again.",
                    innerException: nullSigningInvitationManagementException);

            // when
            ValueTask<SigningSession> sendDocumentTask =
                this.signingInvitationManagementService.SendDocumentAsync(
                    someSigningInvitation, randomCancellationToken);

            SigningInvitationManagementValidationException actualException =
                await Assert.ThrowsAsync<SigningInvitationManagementValidationException>(
                    sendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfSigningInvitationIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningInvitation invalidSigningInvitation = CreateRandomSigningInvitation();
            invalidSigningInvitation.Id = Guid.Empty;
            invalidSigningInvitation.TenantId = Guid.Empty;
            invalidSigningInvitation.DocumentId = Guid.Empty;
            invalidSigningInvitation.SentBy = " ";
            invalidSigningInvitation.Signers = [];

            var invalidSigningInvitationManagementException =
                new InvalidSigningInvitationManagementException(
                    message: "Signing invitation is invalid, fix the errors and try again.");

            invalidSigningInvitationManagementException.AddData(
                key: nameof(SigningInvitation.Id),
                values: "Required");

            invalidSigningInvitationManagementException.AddData(
                key: nameof(SigningInvitation.TenantId),
                values: "Required");

            invalidSigningInvitationManagementException.AddData(
                key: nameof(SigningInvitation.DocumentId),
                values: "Required");

            invalidSigningInvitationManagementException.AddData(
                key: nameof(SigningInvitation.SentBy),
                values: "Required");

            invalidSigningInvitationManagementException.AddData(
                key: nameof(SigningInvitation.Signers),
                values: "At least one signer is required");

            var expectedException =
                new SigningInvitationManagementValidationException(
                    message: "Signing invitation management validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningInvitationManagementException);

            // when
            ValueTask<SigningSession> sendDocumentTask =
                this.signingInvitationManagementService.SendDocumentAsync(
                    invalidSigningInvitation, randomCancellationToken);

            SigningInvitationManagementValidationException actualException =
                await Assert.ThrowsAsync<SigningInvitationManagementValidationException>(
                    sendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        public static TheoryData<string, Action<SigningInvitation>> MissingParts()
        {
            return new TheoryData<string, Action<SigningInvitation>>
            {
                { "Document content", signingInvitation => signingInvitation.Content = null },
                { "Signers", signingInvitation => signingInvitation.Signers = null },
                { "Signer", signingInvitation => signingInvitation.Signers = [null] },
                { "Signature places", signingInvitation => signingInvitation.Signers[0].Places = null },
                { "Signature place", signingInvitation => signingInvitation.Signers[0].Places = [null] }
            };
        }
    }
}
