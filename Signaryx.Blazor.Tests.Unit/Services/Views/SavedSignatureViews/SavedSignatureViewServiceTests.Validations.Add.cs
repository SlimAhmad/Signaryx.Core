// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.SavedSignatureViews;
using Signaryx.Blazor.Models.Views.SavedSignatureViews.Exceptions;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.SavedSignatureViews
{
    public partial class SavedSignatureViewServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfSavedSignatureViewIsNullAndLogItAsync()
        {
            // given
            var invalidSavedSignatureViewException =
                new InvalidSavedSignatureViewException(message: "Saved signature is null.");

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.savedSignatureViewService.AddSavedSignatureViewAsync(
                        savedSignatureView: null, cancellationToken),
                invalidSavedSignatureViewException);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfSavedSignatureViewIsInvalidAndLogItAsync()
        {
            // given
            var invalidSavedSignatureView = new SavedSignatureView();

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.savedSignatureViewService.AddSavedSignatureViewAsync(
                        invalidSavedSignatureView, cancellationToken),
                CreateInvalidException(
                    (nameof(SavedSignatureView.TenantId), "Required"),
                    (nameof(SavedSignatureView.UserId), "Required"),
                    (nameof(SavedSignatureView.Name), "Required"),
                    ("Signature", "Draw, type or upload a signature")));

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        private static InvalidSavedSignatureViewException CreateInvalidException(params (string Key, string Reason)[] errors)
        {
            var invalidSavedSignatureViewException =
                new InvalidSavedSignatureViewException(message: "Saved signature is invalid, fix the errors and try again.");

            foreach ((string key, string reason) in errors)
            {
                invalidSavedSignatureViewException.UpsertDataList(key, reason);
            }

            return invalidSavedSignatureViewException;
        }

        private async Task VerifyIsRefusedAsync(
            Func<CancellationToken, Task> action,
            InvalidSavedSignatureViewException innerException)
        {
            var expectedSavedSignatureViewValidationException =
                new SavedSignatureViewValidationException(
                    message: "Saved signature view validation error occurred, fix the errors and try again.",
                    innerException: innerException);

            SavedSignatureViewValidationException actualSavedSignatureViewValidationException =
                await Assert.ThrowsAsync<SavedSignatureViewValidationException>(
                    () => action(TestContext.Current.CancellationToken));

            actualSavedSignatureViewValidationException.SameExceptionAs(expectedSavedSignatureViewValidationException)
                .Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSavedSignatureViewValidationException))),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
