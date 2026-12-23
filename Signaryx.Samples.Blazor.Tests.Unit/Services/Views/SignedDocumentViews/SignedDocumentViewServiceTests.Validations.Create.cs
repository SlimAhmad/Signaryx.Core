// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.SignedDocumentViews;
using Signaryx.Samples.Blazor.Models.Views.SignedDocumentViews.Exceptions;
using Xeptions;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.SignedDocumentViews
{
    public partial class SignedDocumentViewServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfAgreementViewIsNullAndLogItAsync()
        {
            // given, when, then
            await VerifyCreateIsRefusedAsync(agreementView: null, reason: "Agreement is null.");
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfNotEveryoneSignedAndLogItAsync()
        {
            // given
            AgreementView openAgreementView =
                CreateAgreementView(status: SigningSessionStatus.InProgress);

            // when, then
            await VerifyCreateIsRefusedAsync(openAgreementView, reason: "Not everyone signed yet.");
        }

        private async Task VerifyCreateIsRefusedAsync(AgreementView agreementView, string reason)
        {
            var expectedSignedDocumentViewValidationException =
                new SignedDocumentViewValidationException(
                    message: "Signed document view validation error occurred, fix the errors and try again.",
                    innerException: new InvalidSignedDocumentViewException(message: reason));

            ValueTask<SignedDocumentView> createSignedDocumentViewTask =
                this.signedDocumentViewService.CreateSignedDocumentViewAsync(
                    agreementView, TestContext.Current.CancellationToken);

            SignedDocumentViewValidationException actualSignedDocumentViewValidationException =
                await Assert.ThrowsAsync<SignedDocumentViewValidationException>(
                    createSignedDocumentViewTask.AsTask);

            actualSignedDocumentViewValidationException
                .SameExceptionAs(expectedSignedDocumentViewValidationException)
                    .Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSignedDocumentViewValidationException))),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }
    }
}
