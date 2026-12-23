// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.SigningViews;
using Signaryx.Samples.Blazor.Services.Views.SigningViews;
using Signaryx.Samples.Blazor.Views.Components;

namespace Signaryx.Samples.Blazor.Tests.Unit.Views.Components
{
    public class SigningComponentTests : ComponentTests
    {
        private readonly Mock<ISigningViewService> signingViewServiceMock = new Mock<ISigningViewService>();
        private readonly AgreementView agreementView = CreateAgreementView();
        private SigningSessionStatus? answeredStatus;

        public SigningComponentTests()
        {
            Services.AddSingleton(this.signingViewServiceMock.Object);
            SetupTurn(isTurn: true);
        }

        [Fact]
        public void ShouldAskForSignatureAtOnceIfCodeIsNotRequired()
        {
            // given, when
            IRenderedComponent<SigningComponent> component = RenderComponent(this.agreementView.Signers.First());

            // then
            component.FindAll("canvas").Should().ContainSingle();
            component.Markup.Should().NotContain("Send me a code");
        }

        [Fact]
        public async Task ShouldAskForSignatureAfterCodeIsConfirmedAsync()
        {
            // given
            SignerView signer = this.agreementView.Signers.Last();
            IRenderedComponent<SigningComponent> component = RenderComponent(signer);

            this.signingViewServiceMock.Setup(service =>
                service.SendCodeAsync(It.IsAny<SigningView>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(DateTimeOffset.UtcNow);

            this.signingViewServiceMock.Setup(service =>
                service.ConfirmCodeAsync(
                    It.Is<SigningView>(signing => signing.Code == "123456" && signing.SignerId == signer.Id),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(true);

            // when
            int canvasCountBefore = component.FindAll("canvas").Count;
            await FindButton(component, "Send me a code").ClickAsync();
            await component.Find("input").InputAsync("123456");
            await FindButton(component, "Confirm").ClickAsync();

            // then
            canvasCountBefore.Should().Be(0);
            component.FindAll("canvas").Should().ContainSingle();
        }

        [Fact]
        public async Task ShouldOfferCodeOnlyWhenItIsTheTurnOfTheSignerAsync()
        {
            // given
            SetupTurn(isTurn: false);
            IRenderedComponent<SigningComponent> component = RenderComponent(this.agreementView.Signers.Last());
            string markupBefore = component.Markup;
            SetupTurn(isTurn: true);

            // when
            await FindButton(component, "Check again").ClickAsync();

            // then
            markupBefore.Should().Contain("It isn't your turn to sign yet");
            markupBefore.Should().NotContain("Send me a code");
            component.Markup.Should().Contain("Send me a code");
        }

        [Fact]
        public async Task ShouldRenderErrorIfNothingIsDrawnAsync()
        {
            // given
            IRenderedComponent<SigningComponent> component = RenderComponent(this.agreementView.Signers.First());

            this.signingViewServiceMock.Setup(service =>
                service.SignAsync(
                    It.Is<SigningView>(signing => signing.SignatureImage.Length == 0),
                    It.IsAny<CancellationToken>()))
                        .ThrowsAsync(CreateRefusal("SignatureImage", "Draw, type or upload your signature"));

            // when
            await FindButton(component, "Sign document").ClickAsync();

            // then
            component.Find("[role=alert]").TextContent.Should().Contain("Draw, type or upload your signature");
            FindButton(component, "Sign document").HasAttribute("disabled").Should().BeFalse();
        }

        [Fact]
        public async Task ShouldRenderErrorIfCodeIsWrongAsync()
        {
            // given
            IRenderedComponent<SigningComponent> component = RenderComponent(this.agreementView.Signers.Last());

            this.signingViewServiceMock.Setup(service =>
                service.ConfirmCodeAsync(It.IsAny<SigningView>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(CreateRefusal("Code", "Code is wrong"));

            // when
            await FindButton(component, "Send me a code").ClickAsync();
            await FindButton(component, "Confirm").ClickAsync();

            // then
            component.Find("[role=alert]").TextContent.Should().Contain("Code is wrong");
            component.FindAll("canvas").Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldDeclineAsync()
        {
            // given
            IRenderedComponent<SigningComponent> component = RenderComponent(this.agreementView.Signers.First());

            this.signingViewServiceMock.Setup(service =>
                service.DeclineAsync(
                    It.Is<SigningView>(signing => signing.DeclineReason == "Wrong date"),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(SigningSessionStatus.Declined);

            // when
            await component.FindAll("input[type=text]").Last().InputAsync("Wrong date");
            await FindButton(component, "Decline").ClickAsync();

            // then
            this.answeredStatus.Should().Be(SigningSessionStatus.Declined);
            component.Markup.Should().Contain("Your answer is recorded");
        }

        private void SetupTurn(bool isTurn)
        {
            this.signingViewServiceMock.Setup(service =>
                service.IsTurnAsync(It.IsAny<SigningView>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(isTurn);
        }

        private IRenderedComponent<SigningComponent> RenderComponent(SignerView signer)
        {
            return Render<SigningComponent>(parameters => parameters
                .Add(component => component.Agreement, this.agreementView)
                .Add(component => component.Signer, signer)
                .Add(component => component.OnAnswered, status => this.answeredStatus = status));
        }
    }
}
