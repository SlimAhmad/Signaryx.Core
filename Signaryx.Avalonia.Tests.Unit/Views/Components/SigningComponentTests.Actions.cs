// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using FluentAssertions;
using Moq;
using Signaryx.Avalonia.Models.Views.SigningViews;
using Signaryx.Avalonia.Views.Bases;

namespace Signaryx.Avalonia.Tests.Unit.Views.Components
{
    public partial class SigningComponentTests
    {
        [AvaloniaFact]
        public void ShouldSignWithDrawing()
        {
            // given
            byte[] sentImage = null;
            RenderState(SigningViewState.Signing);

            this.serviceMock.Setup(service =>
                service.SignDocumentAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
                    .Callback((byte[] image, CancellationToken _) => sentImage = image)
                    .ReturnsAsync(CreateSigningView(SigningViewState.Completed));

            // when
            DrawSignature();
            Click("SignButton");

            // then
            sentImage.Should().StartWith([0x89, 0x50, 0x4E, 0x47]);
            IsShown("SignPanel").Should().BeFalse();
            this.raisedStates.Should().Equal(SigningViewState.Signing, SigningViewState.Completed);

            // The signed document replaces the one that was read before.
            this.serviceMock.Verify(service =>
                service.RetrieveDocumentPagesAsync(It.IsAny<CancellationToken>()),
                    Times.Exactly(2));
        }

        [AvaloniaFact]
        public void ShouldSignWithTypedName()
        {
            // given
            RenderState(SigningViewState.Signing);

            this.serviceMock.Setup(service =>
                service.SignDocumentAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateSigningView(SigningViewState.Signed));

            // when
            Find<TextBox>("NameBox").Text = "Ada Obi";
            Update();
            Click("SignButton");

            // then
            Find<TextBlock>("StatusText").Text.Should().Be("You have signed. Other people still have to sign.");
        }

        [AvaloniaFact]
        public void ShouldClearSignature()
        {
            // given
            RenderState(SigningViewState.Signing);
            Find<TextBox>("NameBox").Text = "Ada Obi";
            DrawSignature();

            // when
            Click("ClearButton");

            // then
            Find<SignaturePad>("Pad").IsEmpty.Should().BeTrue();
            Find<TextBox>("NameBox").Text.Should().BeNullOrEmpty();
            Find<Button>("SignButton").IsEnabled.Should().BeFalse();
        }

        [AvaloniaFact]
        public void ShouldSignOnlyOnce()
        {
            // given
            var signingSource = new TaskCompletionSource<SigningView>();
            RenderState(SigningViewState.Signing);

            this.serviceMock.Setup(service =>
                service.SignDocumentAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
                    .Returns(new ValueTask<SigningView>(signingSource.Task));

            DrawSignature();

            // when
            Click("SignButton");

            // then
            Assert.Throws<InvalidOperationException>(() => Click("SignButton"));
            IsShown("LoadingProgress").Should().BeTrue();
        }

        [AvaloniaFact]
        public void ShouldConfirmCodeBeforeSigning()
        {
            // given
            RenderState(SigningViewState.ConfirmingCode, requiresCode: true);
            DateTimeOffset expirationDate = DateTimeOffset.Now.AddMinutes(10);

            this.serviceMock.Setup(service =>
                service.AddSigningCodeAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(expirationDate);

            this.serviceMock.Setup(service =>
                service.ConfirmSigningCodeAsync("123456", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateSigningView(SigningViewState.Signing, requiresCode: true));

            bool isSignShownBefore = IsShown("SignPanel");
            bool isCodeBoxShownBefore = IsShown("CodeBox");

            // when
            Click("SendCodeButton");
            string codeText = Find<TextBlock>("CodeText").Text;
            Find<TextBox>("CodeBox").Text = " 123456 ";
            Update();
            Click("ConfirmButton");

            // then
            isSignShownBefore.Should().BeFalse();
            isCodeBoxShownBefore.Should().BeFalse();
            codeText.Should().StartWith($"We sent you a code. It works until {expirationDate.LocalDateTime:t}");
            IsShown("CodePanel").Should().BeFalse();
            IsShown("SignPanel").Should().BeTrue();
        }

        [AvaloniaTheory]
        [InlineData("en-CA")]
        [InlineData("en-GB")]
        public void ShouldEndTimeWithOneFullStop(string cultureName)
        {
            // given
            CultureInfo originalCulture = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
            var evening = new DateTime(2026, 12, 23, 20, 30, 0, DateTimeKind.Local);
            SigningView signingView = CreateSigningView(SigningViewState.ConfirmingCode, requiresCode: true);
            signingView.ExpirationDate = evening;
            SetupSigningView(signingView);

            this.serviceMock.Setup(service =>
                service.AddSigningCodeAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(evening);

            try
            {
                // when
                Render();
                Click("SendCodeButton");

                // then
                Find<TextBlock>("CodeText").Text.Should().EndWith(".").And.NotEndWith("..");
                Find<TextBlock>("ExpirationText").Text.Should().EndWith(".").And.NotEndWith("..");
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        [AvaloniaFact]
        public void ShouldAskForNewCode()
        {
            // given
            RenderState(SigningViewState.Signing, requiresCode: true);

            this.serviceMock.Setup(service =>
                service.AddSigningCodeAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(DateTimeOffset.Now);

            // when
            Click("NewCodeButton");

            // then
            IsShown("CodeBox").Should().BeTrue();
            IsShown("SignPanel").Should().BeFalse();
        }

        [AvaloniaFact]
        public void ShouldDeclineWithReason()
        {
            // given
            RenderState(SigningViewState.Signing);

            this.serviceMock.Setup(service =>
                service.DeclineDocumentAsync("Wrong salary", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateSigningView(SigningViewState.Declined));

            // when
            Click("DeclineButton");
            bool canDeclineWithoutReason = Find<Button>("ConfirmDeclineButton").IsEnabled;
            bool isSignShown = IsShown("SignPanel");
            Find<TextBox>("ReasonBox").Text = "Wrong salary";
            Update();
            Click("ConfirmDeclineButton");

            // then
            canDeclineWithoutReason.Should().BeFalse();
            isSignShown.Should().BeFalse();
            IsShown("DeclinePanel").Should().BeFalse();
            this.raisedStates.Should().EndWith(SigningViewState.Declined);
        }

        [AvaloniaFact]
        public void ShouldGoBackFromDeclining()
        {
            // given
            RenderState(SigningViewState.Signing);
            Click("DeclineButton");

            // when
            Click("CancelDeclineButton");

            // then
            IsShown("SignPanel").Should().BeTrue();
            IsShown("DeclinePanel").Should().BeFalse();
        }

        [AvaloniaFact]
        public void ShouldStopWorkIfScreenIsClosed()
        {
            // given
            CancellationToken usedToken = default;

            this.serviceMock.Setup(service =>
                service.RetrieveSigningViewAsync(It.IsAny<CancellationToken>()))
                    .Returns(async (CancellationToken cancellationToken) =>
                    {
                        usedToken = cancellationToken;
                        await Task.Delay(Timeout.Infinite, cancellationToken);

                        return null;
                    });

            Render();

            // when
            this.window.Close();
            Update();

            // then
            usedToken.IsCancellationRequested.Should().BeTrue();
        }
    }
}
