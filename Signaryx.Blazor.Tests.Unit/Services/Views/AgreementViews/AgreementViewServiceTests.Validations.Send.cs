// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.AgreementViews;
using Signaryx.Blazor.Models.Views.AgreementViews.Exceptions;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.AgreementViews
{
    public partial class AgreementViewServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfAgreementViewIsNullAndLogItAsync()
        {
            // given
            AgreementView nullAgreementView = null;
            var nullAgreementException = new InvalidAgreementViewException(message: "Agreement is null.");

            // when, then
            await VerifySendIsRefusedAsync(nullAgreementView, nullAgreementException);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfAgreementViewIsInvalidAndLogItAsync()
        {
            // given
            var invalidAgreementView = new AgreementView();
            InvalidAgreementViewException invalidAgreementViewException = CreateInvalidException();
            invalidAgreementViewException.UpsertDataList(nameof(AgreementView.TenantId), "Required");
            invalidAgreementViewException.UpsertDataList(nameof(AgreementView.SenderId), "Required");

            invalidAgreementViewException.UpsertDataList(
                nameof(AgreementView.DaysToSign), "Give people at least one day");

            invalidAgreementViewException.UpsertDataList(nameof(AgreementView.Content), "Choose a PDF");
            invalidAgreementViewException.UpsertDataList(nameof(AgreementView.DocumentName), "Required");
            invalidAgreementViewException.UpsertDataList(nameof(AgreementView.Signers), "Add at least one signer");

            // when, then
            await VerifySendIsRefusedAsync(invalidAgreementView, invalidAgreementViewException);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfSignerIsInvalidAndLogItAsync()
        {
            // given
            AgreementView invalidAgreementView = CreateAgreementView();
            SignerView invalidSigner = invalidAgreementView.Signers.Last();
            invalidSigner.Name = " ";
            invalidSigner.Email = null;
            invalidSigner.PageNumber = 0;
            InvalidAgreementViewException invalidAgreementViewException = CreateInvalidException();
            invalidAgreementViewException.UpsertDataList("Signer 2 name", "Required");
            invalidAgreementViewException.UpsertDataList("Signer 2 email", "Required");
            invalidAgreementViewException.UpsertDataList("Signer 2 signature", "Click the page where they sign");

            // when, then
            await VerifySendIsRefusedAsync(invalidAgreementView, invalidAgreementViewException);
        }

        private static InvalidAgreementViewException CreateInvalidException() =>
            new InvalidAgreementViewException(message: "Agreement is invalid, fix the errors and try again.");

        private async Task VerifySendIsRefusedAsync(
            AgreementView agreementView,
            InvalidAgreementViewException innerException)
        {
            var expectedAgreementViewValidationException =
                new AgreementViewValidationException(
                    message: "Agreement view validation error occurred, fix the errors and try again.",
                    innerException: innerException);

            ValueTask<AgreementView> sendAgreementViewTask =
                this.agreementViewService.SendAgreementViewAsync(
                    agreementView, TestContext.Current.CancellationToken);

            AgreementViewValidationException actualAgreementViewValidationException =
                await Assert.ThrowsAsync<AgreementViewValidationException>(sendAgreementViewTask.AsTask);

            actualAgreementViewValidationException.SameExceptionAs(expectedAgreementViewValidationException)
                .Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedAgreementViewValidationException))),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.identifierBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
        }
    }
}
