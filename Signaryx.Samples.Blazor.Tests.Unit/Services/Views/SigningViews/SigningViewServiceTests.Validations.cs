// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Samples.Blazor.Models.Views.SigningViews;
using Signaryx.Samples.Blazor.Models.Views.SigningViews.Exceptions;
using Xeptions;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.SigningViews
{
    public partial class SigningViewServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendCodeIfSigningViewIsNullAndLogItAsync()
        {
            // given
            var invalidSigningViewException = new InvalidSigningViewException(message: "Signing is null.");

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signingViewService.SendCodeAsync(signingView: null, cancellationToken),
                invalidSigningViewException);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnConfirmCodeIfCodeIsMissingAndLogItAsync()
        {
            // given
            SigningView invalidSigningView = CreateSigningView();
            invalidSigningView.Code = " ";

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signingViewService.ConfirmCodeAsync(invalidSigningView, cancellationToken),
                CreateInvalidException(nameof(SigningView.Code), "Enter the code"));
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSignIfSignatureIsMissingAndLogItAsync()
        {
            // given
            SigningView invalidSigningView = CreateSigningView();
            invalidSigningView.SignatureImage = [];

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signingViewService.SignAsync(invalidSigningView, cancellationToken),
                CreateInvalidException(
                    nameof(SigningView.SignatureImage), "Draw, type or upload your signature"));
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnDeclineIfReasonIsMissingAndLogItAsync()
        {
            // given
            SigningView invalidSigningView = CreateSigningView();
            invalidSigningView.DeclineReason = null;

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signingViewService.DeclineAsync(invalidSigningView, cancellationToken),
                CreateInvalidException(nameof(SigningView.DeclineReason), "Say why you decline"));
        }

        private static InvalidSigningViewException CreateInvalidException(string key, string value)
        {
            var invalidSigningViewException =
                new InvalidSigningViewException(message: "Signing is invalid, fix the errors and try again.");

            invalidSigningViewException.UpsertDataList(key, value);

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
            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }
    }
}
