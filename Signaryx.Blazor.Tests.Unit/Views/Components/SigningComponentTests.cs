// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Blazor.Models.Views.SigningViews;
using Signaryx.Blazor.Services.Views.SigningViews;
using Signaryx.Blazor.Views.Components;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Tests.Unit.Views.Components
{
    public class SigningComponentTests : ComponentTests
    {
        private readonly Mock<ISigningViewService> signingViewServiceMock = new Mock<ISigningViewService>();
        private readonly Guid tenantId = Guid.NewGuid();
        private readonly Guid signingSessionId = Guid.NewGuid();
        private readonly Guid participantId = Guid.NewGuid();
        private SigningView answeredSigningView;
        private int sentCodeCount;

        public SigningComponentTests()
        {
            Services.AddSingleton(this.signingViewServiceMock.Object);
            SetupContent(ReadSamplePdf());
        }

        [Fact]
        public void ShouldAskForSignatureAtOnceIfCodeIsNotRequired()
        {
            // given
            SetupSigning(SigningViewState.Signing);

            // when
            IRenderedComponent<SigningComponent> component = RenderComponent();
            WaitForPages(component);

            // then
            component.Markup.Should().Contain("Ada Obi, please sign Offer letter.pdf");
            component.FindAll("canvas").Should().ContainSingle();
            component.Find(".mark").TextContent.Should().Be("Sign here");
            component.Markup.Should().NotContain("My code expired");
        }

        [Theory]
        [InlineData(SigningViewState.Signed, "Your signature is recorded")]
        [InlineData(SigningViewState.Completed, "Everyone signed")]
        [InlineData(SigningViewState.Declined, "This document was declined")]
        [InlineData(SigningViewState.Expired, "The time to sign this document has passed")]
        [InlineData(SigningViewState.Cancelled, "The sender withdrew this document")]
        public void ShouldOfferNothingIfThereIsNothingToSign(SigningViewState state, string expectedText)
        {
            // given
            SetupSigning(state);

            // when
            IRenderedComponent<SigningComponent> component = RenderComponent();

            // then
            component.Find("[role=status]").TextContent.Should().Contain(expectedText);
            component.Markup.Should().NotContain("please sign");
            component.FindAll("button").Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldAskForSignatureAfterCodeIsConfirmedAsync()
        {
            // given
            SetupSigning(SigningViewState.ConfirmingCode);
            IRenderedComponent<SigningComponent> component = RenderComponent();

            this.signingViewServiceMock.Setup(service =>
                service.SendCodeAsync(It.Is(IsActionOfSigner()), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(DateTimeOffset.UtcNow);

            this.signingViewServiceMock.Setup(service =>
                service.ConfirmCodeAsync(It.Is(IsActionOfSigner()), "123456", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateSigningView(SigningViewState.Signing));

            // when
            int canvasCountBefore = component.FindAll("canvas").Count;
            await FindButton(component, "Send me a code").ClickAsync();
            await component.Find("input").InputAsync("123456");
            await FindButton(component, "Confirm").ClickAsync();

            // then
            canvasCountBefore.Should().Be(0);
            this.sentCodeCount.Should().Be(1);
            component.FindAll("canvas").Should().ContainSingle();
        }

        [Fact]
        public async Task ShouldOfferNewCodeIfConfirmedCodeExpiredAsync()
        {
            // given
            SetupSigning(SigningViewState.Signing, requiresCode: true);
            IRenderedComponent<SigningComponent> component = RenderComponent();

            // when
            await FindButton(component, "My code expired").ClickAsync();

            // then
            FindButton(component, "Send me a code").Should().NotBeNull();
            component.FindAll("canvas").Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldOfferCodeOnlyWhenItIsTheTurnOfTheSignerAsync()
        {
            // given
            SetupSigning(SigningViewState.Waiting);
            IRenderedComponent<SigningComponent> component = RenderComponent();
            string markupBefore = component.Markup;

            this.signingViewServiceMock.Setup(service =>
                service.RefreshSigningViewAsync(It.Is(IsActionOfSigner()), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateSigningView(SigningViewState.ConfirmingCode));

            // when
            await FindButton(component, "Check again").ClickAsync();

            // then
            markupBefore.Should().Contain("It isn't your turn to sign yet");
            markupBefore.Should().NotContain("Send me a code");
            component.Markup.Should().Contain("Send me a code");
        }

        [Fact]
        public async Task ShouldOpenPageOfProviderAsync()
        {
            // given
            SetupSigning(SigningViewState.SigningWithProvider);
            IRenderedComponent<SigningComponent> component = RenderComponent();

            this.signingViewServiceMock.Setup(service =>
                service.RetrieveSigningPageAsync(It.Is(IsActionOfSigner()), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new Uri("https://signing.example/s/abc"));

            // when
            await FindButton(component, "Find my page").ClickAsync();

            // then
            component.Find("a").GetAttribute("href").Should().Be("https://signing.example/s/abc");
            component.Find("a").GetAttribute("rel").Should().Contain("noopener");
        }

        [Fact]
        public async Task ShouldSignWithDrawnSignatureAsync()
        {
            // given
            SetupDrawnSignature([1, 2, 3]);
            SetupSigning(SigningViewState.Signing);
            SigningView completedSigningView = CreateSigningView(SigningViewState.Completed);

            this.signingViewServiceMock.Setup(service =>
                service.SignAsync(
                    It.Is(IsActionOfSigner()),
                    It.Is<byte[]>(image => image.SequenceEqual(new byte[] { 1, 2, 3 })),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(completedSigningView);

            IRenderedComponent<SigningComponent> component = RenderComponent();
            WaitForPages(component);

            // when
            await FindButton(component, "Sign document").ClickAsync();

            // then
            this.answeredSigningView.Should().BeSameAs(completedSigningView);
            component.Markup.Should().Contain("Everyone signed");

            this.signingViewServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(It.Is(IsActionOfSigner()), It.IsAny<CancellationToken>()),
                    Times.Exactly(2));
        }

        [Fact]
        public async Task ShouldRenderErrorIfNothingIsDrawnAsync()
        {
            // given
            SetupSigning(SigningViewState.Signing);

            this.signingViewServiceMock.Setup(service =>
                service.SignAsync(
                    It.IsAny<SigningAction>(),
                    It.Is<byte[]>(image => image.Length == 0),
                    It.IsAny<CancellationToken>()))
                        .ThrowsAsync(CreateRefusal("Signature", "Draw, type or upload your signature"));

            IRenderedComponent<SigningComponent> component = RenderComponent();
            WaitForPages(component);

            // when
            await FindButton(component, "Sign document").ClickAsync();

            // then
            component.Find("[role=alert]").TextContent.Should().Contain("Draw, type or upload your signature");
            IsDisabled(component, "Sign document").Should().BeFalse();
            this.answeredSigningView.Should().BeNull();
        }

        [Fact]
        public void ShouldNotSignDocumentThatCannotBeShown()
        {
            // given
            SetupContent([1, 2, 3]);
            SetupSigning(SigningViewState.Signing);

            // when
            IRenderedComponent<SigningComponent> component = RenderComponent();
            WaitForUnreadableDocument(component);

            // then
            IsDisabled(component, "Sign document").Should().BeTrue();
        }

        [Fact]
        public async Task ShouldRenderErrorIfCodeIsWrongAsync()
        {
            // given
            SetupSigning(SigningViewState.ConfirmingCode);

            this.signingViewServiceMock.Setup(service =>
                service.ConfirmCodeAsync(
                    It.IsAny<SigningAction>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                        .ThrowsAsync(CreateRefusal("Code", "Code is wrong"));

            IRenderedComponent<SigningComponent> component = RenderComponent();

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
            SetupSigning(SigningViewState.Signing);
            SigningView declinedSigningView = CreateSigningView(SigningViewState.Declined);

            this.signingViewServiceMock.Setup(service =>
                service.DeclineAsync(
                    It.Is<SigningAction>(signingAction => signingAction.Detail == "Wrong date"),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(declinedSigningView);

            IRenderedComponent<SigningComponent> component = RenderComponent();

            // when
            await component.FindAll("input[type=text]").Last().InputAsync("Wrong date");
            await FindButton(component, "Decline").ClickAsync();

            // then
            this.answeredSigningView.Should().BeSameAs(declinedSigningView);
            component.Markup.Should().Contain("This document was declined");
        }

        // Without another name from the application, the signer's email is on the audit trail.
        private Expression<Func<SigningAction, bool>> IsActionOfSigner()
        {
            return signingAction =>
                signingAction.TenantId == this.tenantId
                    && signingAction.SigningSessionId == this.signingSessionId
                    && signingAction.ParticipantId == this.participantId
                    && signingAction.ActorId == "ada@acme.example"
                    && signingAction.IpAddress == "203.0.113.7";
        }

        private void SetupSigning(SigningViewState state, bool requiresCode = false)
        {
            SigningView signingView = CreateSigningView(state);
            signingView.RequiresCode = requiresCode;

            this.signingViewServiceMock.Setup(service =>
                service.RetrieveSigningViewAsync(It.IsAny<SigningAction>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(signingView);
        }

        private void SetupContent(byte[] content)
        {
            this.signingViewServiceMock.Setup(service =>
                service.RetrieveDocumentContentAsync(It.IsAny<SigningAction>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(content);
        }

        private static SigningView CreateSigningView(SigningViewState state)
        {
            return new SigningView
            {
                DocumentName = "Offer letter.pdf",
                SignerName = "Ada Obi",
                SignerEmail = "ada@acme.example",
                ProviderName = state is SigningViewState.SigningWithProvider ? "DocuSeal" : null,

                HasDocument = state is not (SigningViewState.Declined
                    or SigningViewState.Expired
                    or SigningViewState.Cancelled),

                State = state,

                Fields =
                [
                    new SigningFieldView
                    {
                        PageNumber = 1,
                        Left = 0.1,
                        Top = 0.2,
                        Width = 0.3,
                        Height = 0.06
                    }
                ]
            };
        }

        private IRenderedComponent<SigningComponent> RenderComponent()
        {
            return Render<SigningComponent>(parameters => parameters
                .Add(component => component.TenantId, this.tenantId)
                .Add(component => component.SigningSessionId, this.signingSessionId)
                .Add(component => component.ParticipantId, this.participantId)
                .Add(component => component.IpAddress, "203.0.113.7")
                .Add(component => component.OnCodeSent, () => this.sentCodeCount++)
                .Add(component => component.OnAnswered, signingView => this.answeredSigningView = signingView));
        }
    }
}
