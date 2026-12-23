// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using FluentAssertions;
using Moq;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages.Exceptions;
using Signaryx.Avalonia.Models.Services.Foundations.Signings.Exceptions;
using Signaryx.Avalonia.Models.Services.Orchestrations.SigningViews.Exceptions;
using Signaryx.Avalonia.Models.Views.SigningViews;
using Xeptions;

namespace Signaryx.Avalonia.Tests.Unit.Views.Components
{
    public partial class SigningComponentTests
    {
        public static TheoryData<Xeption, string> LoadingErrors()
        {
            var exception = new Exception("Technical details.");

            return new TheoryData<Xeption, string>
            {
                {
                    Refuse(new UnauthorizedSigningException("Refused.", exception, exception.Data)),
                    "This link has expired or no longer works. Ask the sender for a new one."
                },
                {
                    Refuse(new NotFoundSigningException("Refused.", exception, exception.Data)),
                    "We can't find this document. Ask the sender for a new link."
                },
                {
                    Refuse(new LockedSigningException("Refused.", exception, exception.Data)),
                    "Something else changed this document at the same time. Try again."
                },
                {
                    Refuse(new RefusedSigningException("Refused.", exception, exception.Data)),
                    "We can't open the document. Try again, or ask the sender."
                },
                {
                    Refuse(new UnreadableDocumentPageException("Refused.", exception, exception.Data)),
                    "We can't show this document, so it can't be signed here. Ask the sender for another file."
                },
                {
                    new SigningViewOrchestrationDependencyException("Failed.", new Xeption("Failed.")),
                    "We can't reach the signing service. Check your connection and try again."
                },
                {
                    new SigningViewOrchestrationServiceException("Failed.", new Xeption("Failed.")),
                    "Something went wrong. Try again, or ask the sender for help."
                }
            };
        }

        [AvaloniaTheory]
        [MemberData(nameof(LoadingErrors), DisableDiscoveryEnumeration = true)]
        public void ShouldExplainErrorAndTryAgain(Xeption exception, string expectedMessage)
        {
            // given
            SetupSigningView(CreateSigningView(SigningViewState.Signing));

            this.serviceMock.Setup(service =>
                service.RetrieveDocumentPagesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(exception);

            Render();
            string actualMessage = Find<TextBlock>("ErrorText").Text;
            bool isSignShown = IsShown("SignPanel");
            SetupSigningView(CreateSigningView(SigningViewState.Signing));

            // when
            Click("RetryButton");

            // then
            actualMessage.Should().Be(expectedMessage);
            isSignShown.Should().BeFalse();
            IsShown("ErrorText").Should().BeFalse();
            IsShown("RetryButton").Should().BeFalse();
            IsShown("SignPanel").Should().BeTrue();
        }

        [AvaloniaFact]
        public void ShouldExplainWrongCode()
        {
            // given
            RenderState(SigningViewState.ConfirmingCode, requiresCode: true);

            this.serviceMock.Setup(service =>
                service.ConfirmSigningCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(CreateRefusal());

            Click("SendCodeButton");
            Find<TextBox>("CodeBox").Text = "000000";
            Update();

            // when
            Click("ConfirmButton");

            // then
            Find<TextBlock>("ErrorText").Text.Should().Be(
                "That code isn't right, or it no longer works. Check it, or ask for a new one.");

            IsShown("RetryButton").Should().BeFalse();
            IsShown("CodeBox").Should().BeTrue();
            IsShown("SendCodeButton").Should().BeTrue();
        }

        [AvaloniaFact]
        public void ShouldExplainRefusedCodeRequest()
        {
            // given
            RenderState(SigningViewState.ConfirmingCode, requiresCode: true);

            this.serviceMock.Setup(service =>
                service.AddSigningCodeAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(CreateRefusal());

            // when
            Click("SendCodeButton");

            // then
            Find<TextBlock>("ErrorText").Text.Should().Be("We can't send a code now. Wait a minute and try again.");
        }

        [AvaloniaTheory]
        [InlineData(false, "We couldn't accept your signature. Try again.")]
        [InlineData(
            true, "We couldn't accept your signature. If you confirmed your code a while ago, ask for a new one.")]
        public void ShouldKeepSignatureIfItIsRefused(bool requiresCode, string expectedMessage)
        {
            // given
            RenderState(SigningViewState.Signing, requiresCode: requiresCode);

            this.serviceMock.Setup(service =>
                service.SignDocumentAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(CreateRefusal());

            DrawSignature();

            // when
            Click("SignButton");

            // then
            Find<TextBlock>("ErrorText").Text.Should().Be(expectedMessage);
            Find<Button>("SignButton").IsEnabled.Should().BeTrue();
        }

        private static Xeption CreateRefusal() =>
            Refuse(new RefusedSigningException("Refused.", new Exception(), new Dictionary<string, string>()));

        private static Xeption Refuse(Xeption innerException) =>
            new SigningViewOrchestrationDependencyValidationException("Refused.", innerException);
    }
}
