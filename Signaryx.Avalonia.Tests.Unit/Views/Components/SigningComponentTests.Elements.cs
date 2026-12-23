// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using FluentAssertions;
using Moq;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages;
using Signaryx.Avalonia.Models.Views.SigningViews;
using Signaryx.Avalonia.Views.Bases;

namespace Signaryx.Avalonia.Tests.Unit.Views.Components
{
    public partial class SigningComponentTests
    {
        [AvaloniaFact]
        public void ShouldShowProgressWhileLoading()
        {
            // given
            var pagesSource = new TaskCompletionSource<List<DocumentPage>>();
            SetupSigningView(CreateSigningView(SigningViewState.Signing));

            this.serviceMock.Setup(service =>
                service.RetrieveDocumentPagesAsync(It.IsAny<CancellationToken>()))
                    .Returns(new ValueTask<List<DocumentPage>>(pagesSource.Task));

            // when
            Render();
            bool isShownWhileLoading = IsShown("LoadingProgress");
            bool isSignShownWhileLoading = IsShown("SignPanel");
            pagesSource.SetResult(CreatePages());
            Update();

            // then
            isShownWhileLoading.Should().BeTrue();
            isSignShownWhileLoading.Should().BeFalse();
            IsShown("LoadingProgress").Should().BeFalse();
            IsShown("SignPanel").Should().BeTrue();
        }

        [AvaloniaFact]
        public void ShouldShowDocumentToSign()
        {
            // when
            RenderState(SigningViewState.Signing);

            // then
            Find<TextBlock>("DocumentNameText").Text.Should().Be("Offer letter.pdf");
            Find<TextBlock>("StatusText").Text.Should().Be("Ada Obi, read the document and then sign it.");
            Find<DocumentPagesBase>("DocumentPages").Pages.Should().HaveCount(2);
            Find<Button>("SignButton").IsEnabled.Should().BeFalse();
            IsShown("DeclineButton").Should().BeTrue();
            IsShown("DeclinePanel").Should().BeFalse();
            IsShown("CodePanel").Should().BeFalse();
            IsShown("NewCodeButton").Should().BeFalse();
            IsShown("ProviderPanel").Should().BeFalse();
            IsShown("ErrorText").Should().BeFalse();
        }

        [AvaloniaTheory]
        [InlineData(
            SigningViewState.Waiting, true, "It isn't your turn to sign yet. You can already read the document.")]
        [InlineData(SigningViewState.Signed, true, "You have signed. Other people still have to sign.")]
        [InlineData(SigningViewState.Completed, true, "Everyone has signed. This is the signed document.")]
        [InlineData(SigningViewState.Declined, false, "Someone declined to sign, so this document is closed.")]
        [InlineData(SigningViewState.Expired, false, "The time to sign has passed. Ask the sender for a new request.")]
        [InlineData(SigningViewState.Cancelled, false, "The sender cancelled this document.")]
        public void ShouldShowStateWithoutSignature(
            SigningViewState state, bool isDocumentShown, string expectedStatus)
        {
            // when
            RenderState(state);

            // then
            Find<TextBlock>("StatusText").Text.Should().Be(expectedStatus);
            IsShown("DocumentPages").Should().Be(isDocumentShown);
            IsShown("SignPanel").Should().BeFalse();
            IsShown("CodePanel").Should().BeFalse();
            IsShown("DeclineButton").Should().BeFalse();

            this.serviceMock.Verify(service =>
                service.RetrieveDocumentPagesAsync(It.IsAny<CancellationToken>()),
                    isDocumentShown ? Times.Once : Times.Never);
        }

        [AvaloniaFact]
        public void ShouldMarkWhereSignatureGoesUntilPersonSigned()
        {
            // given
            this.serviceMock.Setup(service =>
                service.SignDocumentAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateSigningView(SigningViewState.Signed));

            // The first page, because the others aren't drawn before the person scrolls to them.
            SigningView signingView = CreateSigningView(SigningViewState.Signing);
            signingView.Fields.ForEach(field => field.PageNumber = 1);
            SetupSigningView(signingView);

            // when
            Render();
            SignHereMark mark = this.window.GetVisualDescendants().OfType<SignHereMark>().Single();
            Rect markArea = mark.Bounds;
            Size pageSize = mark.FindAncestorOfType<DocumentPageBase>().Child.Bounds.Size;
            DrawSignature();
            Click("SignButton");

            // then
            markArea.X.Should().BeApproximately(0.5 * pageSize.Width, precision: 1);
            markArea.Y.Should().BeApproximately(0.25 * pageSize.Height, precision: 1);
            markArea.Width.Should().BeApproximately(0.3 * pageSize.Width, precision: 1);
            markArea.Height.Should().BeApproximately(0.1 * pageSize.Height, precision: 1);
            this.window.GetVisualDescendants().OfType<SignHereMark>().Should().BeEmpty();
        }

        [AvaloniaFact]
        public void ShouldSayThatSigningHasNotStarted()
        {
            // given
            SigningView signingView = CreateSigningView(SigningViewState.Waiting);
            signingView.HasDocument = false;
            SetupSigningView(signingView);

            // when
            Render();

            // then
            Find<TextBlock>("StatusText").Text.Should().Be("This document isn't ready to sign yet.");
        }
    }
}
