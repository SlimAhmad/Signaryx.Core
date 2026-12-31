// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.TrackingViews.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.TrackingViews
{
    public partial class TrackingViewServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfSigningActionIsNullAndLogItAsync()
        {
            // given
            var invalidTrackingViewException = new InvalidTrackingViewException(message: "Agreement is null.");

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.trackingViewService.RetrieveTrackingViewAsync(signingAction: null, cancellationToken),
                invalidTrackingViewException);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRemindIfSigningActionIsNullAndLogItAsync()
        {
            // given
            var invalidTrackingViewException = new InvalidTrackingViewException(message: "Agreement is null.");

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.trackingViewService.RemindSignersAsync(signingAction: null, cancellationToken),
                invalidTrackingViewException);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCancelIfSigningActionIsNullAndLogItAsync()
        {
            // given
            var invalidTrackingViewException = new InvalidTrackingViewException(message: "Agreement is null.");

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.trackingViewService.CancelAgreementAsync(signingAction: null, cancellationToken),
                invalidTrackingViewException);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfSigningActionIsInvalidAndLogItAsync()
        {
            // given
            var invalidSigningAction = new SigningAction();

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.trackingViewService.RetrieveTrackingViewAsync(
                        invalidSigningAction, cancellationToken),
                CreateInvalidException(
                    (nameof(SigningAction.TenantId), "Required"),
                    (nameof(SigningAction.SigningSessionId), "Required")));

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCancelIfActorIsMissingAndLogItAsync()
        {
            // given
            SigningAction invalidSigningAction = CreateSigningAction();
            invalidSigningAction.ActorId = " ";

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.trackingViewService.CancelAgreementAsync(invalidSigningAction, cancellationToken),
                CreateInvalidException((nameof(SigningAction.ActorId), "Required")));

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfDocumentBelongsToAnotherTenantAndLogItAsync()
        {
            // given
            SigningAction inputSigningAction = CreateSigningAction();
            SigningSession signingSession = CreateSigningSession(inputSigningAction);
            Document document = CreateDocument(signingSession);
            document.TenantId = Guid.NewGuid();
            SetupSigningSession(signingSession, document, participants: [], auditEvents: []);

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.trackingViewService.RetrieveTrackingViewAsync(inputSigningAction, cancellationToken),
                new InvalidTrackingViewException(message: "Document is not found."));
        }

        private static InvalidTrackingViewException CreateInvalidException(params (string Key, string Reason)[] errors)
        {
            var invalidTrackingViewException =
                new InvalidTrackingViewException(message: "Tracking is invalid, fix the errors and try again.");

            foreach ((string key, string reason) in errors)
            {
                invalidTrackingViewException.UpsertDataList(key, reason);
            }

            return invalidTrackingViewException;
        }

        private async Task VerifyIsRefusedAsync(
            Func<CancellationToken, Task> action,
            InvalidTrackingViewException innerException)
        {
            var expectedTrackingViewValidationException =
                new TrackingViewValidationException(
                    message: "Tracking view validation error occurred, fix the errors and try again.",
                    innerException: innerException);

            TrackingViewValidationException actualTrackingViewValidationException =
                await Assert.ThrowsAsync<TrackingViewValidationException>(
                    () => action(TestContext.Current.CancellationToken));

            actualTrackingViewValidationException.SameExceptionAs(expectedTrackingViewValidationException)
                .Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedTrackingViewValidationException))),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
