// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.SigningViews.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.SigningViews
{
    public partial class SigningViewServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionIfSigningActionIsNullAndLogItAsync()
        {
            // given
            var invalidSigningViewException = new InvalidSigningViewException(message: "Signing is null.");

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signingViewService.RetrieveSigningViewAsync(signingAction: null, cancellationToken),
                invalidSigningViewException);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfSigningActionIsInvalidAndLogItAsync()
        {
            // given
            var invalidSigningAction = new SigningAction();

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signingViewService.RetrieveSigningViewAsync(invalidSigningAction, cancellationToken),
                CreateInvalidException(
                    (nameof(SigningAction.TenantId), "Required"),
                    (nameof(SigningAction.SigningSessionId), "Required"),
                    (nameof(SigningAction.ParticipantId), "Required")));

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnConfirmCodeIfCodeIsMissingAndLogItAsync(string invalidCode)
        {
            // given
            SigningAction someSigningAction = CreateSigningAction();

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signingViewService.ConfirmCodeAsync(
                        someSigningAction, invalidCode, cancellationToken),
                CreateInvalidException(("Code", "Enter the code")));

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSignIfSignatureIsMissingAndLogItAsync()
        {
            // given
            SigningAction someSigningAction = CreateSigningAction();

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signingViewService.SignAsync(
                        someSigningAction, signatureImage: [], cancellationToken),
                CreateInvalidException(("Signature", "Draw, type or upload your signature")));

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnDeclineIfReasonIsMissingAndLogItAsync()
        {
            // given
            SigningAction invalidSigningAction = CreateSigningAction();
            invalidSigningAction.Detail = null;

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signingViewService.DeclineAsync(invalidSigningAction, cancellationToken),
                CreateInvalidException(("Reason", "Say why you decline")));

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfPersonIsNotAskedToSignAndLogItAsync()
        {
            // given
            SigningAction inputSigningAction = CreateSigningAction();
            SigningSession signingSession = CreateSigningSession(inputSigningAction);

            SetupSigningSession(
                signingSession,
                CreateDocument(signingSession),
                participants: [CreateParticipant(Guid.NewGuid(), order: 1)],
                signatureFields: []);

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signingViewService.RetrieveSigningViewAsync(inputSigningAction, cancellationToken),
                new InvalidSigningViewException(message: "This person isn't asked to sign the document."));
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfDocumentBelongsToAnotherTenantAndLogItAsync()
        {
            // given
            SigningAction inputSigningAction = CreateSigningAction();
            Document document = SetupSigningSession(inputSigningAction, CreateSigningSession(inputSigningAction));
            document.TenantId = Guid.NewGuid();
            var expectedInnerException = new InvalidSigningViewException(message: "Document is not found.");

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signingViewService.RetrieveSigningViewAsync(inputSigningAction, cancellationToken),
                expectedInnerException);
        }

        [Theory]
        [InlineData(SigningSessionStatus.Created)]
        [InlineData(SigningSessionStatus.Declined)]
        [InlineData(SigningSessionStatus.Expired)]
        [InlineData(SigningSessionStatus.Cancelled)]
        public async Task ShouldThrowValidationExceptionOnRetrieveContentIfDocumentIsNotOpenAndLogItAsync(
            SigningSessionStatus status)
        {
            // given
            SigningAction inputSigningAction = CreateSigningAction();
            SetupSigningSession(inputSigningAction, CreateSigningSession(inputSigningAction, status: status));

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signingViewService.RetrieveDocumentContentAsync(
                        inputSigningAction, cancellationToken),
                new InvalidSigningViewException(message: "The document isn't open for reading."));

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentContentAsync(It.IsAny<Document>(), It.IsAny<CancellationToken>()),
                    Times.Never);
        }

        private static InvalidSigningViewException CreateInvalidException(params (string Key, string Reason)[] errors)
        {
            var invalidSigningViewException =
                new InvalidSigningViewException(message: "Signing is invalid, fix the errors and try again.");

            foreach ((string key, string reason) in errors)
            {
                invalidSigningViewException.UpsertDataList(key, reason);
            }

            return invalidSigningViewException;
        }

        private async Task VerifyIsRefusedAsync(
            Func<CancellationToken, Task> action,
            InvalidSigningViewException innerException)
        {
            var expectedSigningViewValidationException =
                new SigningViewValidationException(
                    message: "Signing view validation error occurred, fix the errors and try again.",
                    innerException: innerException);

            SigningViewValidationException actualSigningViewValidationException =
                await Assert.ThrowsAsync<SigningViewValidationException>(
                    () => action(TestContext.Current.CancellationToken));

            actualSigningViewValidationException.SameExceptionAs(expectedSigningViewValidationException)
                .Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSigningViewValidationException))),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
