// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Moq;
using Signaryx.Maui.Models.Services.Foundations.DocumentPages;
using Signaryx.Maui.Models.Views.SigningViews;
using Signaryx.Maui.Views.Bases;

namespace Signaryx.Maui.Tests.Unit.Views.Components
{
    public partial class SigningComponentTests
    {
        [Fact]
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

            // then
            isShownWhileLoading.Should().BeTrue();
            isSignShownWhileLoading.Should().BeFalse();
            IsShown("LoadingProgress").Should().BeFalse();
            IsShown("SignPanel").Should().BeTrue();
        }

        [Fact]
        public void ShouldShowDocumentToSign()
        {
            // when
            RenderState(SigningViewState.Signing);

            // then
            Find<Label>("DocumentNameText").Text.Should().Be("Offer letter.pdf");
            Find<Label>("StatusText").Text.Should().Be("Ada Obi, read the document and then sign it.");
            Find<DocumentPagesBase>("DocumentPages").Pages.Should().HaveCount(2);
            Find<Button>("SignButton").IsEnabled.Should().BeFalse();
            IsShown("DeclineButton").Should().BeTrue();
            IsShown("DeclinePanel").Should().BeFalse();
            IsShown("CodePanel").Should().BeFalse();
            IsShown("NewCodeButton").Should().BeFalse();
            IsShown("ProviderPanel").Should().BeFalse();
            IsShown("ErrorText").Should().BeFalse();
        }

        [Theory]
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
            Find<Label>("StatusText").Text.Should().Be(expectedStatus);
            IsShown("DocumentPages").Should().Be(isDocumentShown);
            IsShown("SignPanel").Should().BeFalse();
            IsShown("CodePanel").Should().BeFalse();
            IsShown("DeclineButton").Should().BeFalse();

            this.serviceMock.Verify(service =>
                service.RetrieveDocumentPagesAsync(It.IsAny<CancellationToken>()),
                    isDocumentShown ? Times.Once : Times.Never);
        }

        [Fact]
        public void ShouldMarkWhereSignatureGoesUntilPersonSigned()
        {
            // given
            this.serviceMock.Setup(service =>
                service.SignDocumentAsync(It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateSigningView(SigningViewState.Signed));

            RenderState(SigningViewState.Signing);
            var documentPages = Find<DocumentPagesBase>("DocumentPages");
            DocumentPageBase firstPage = CreatePageView(documentPages, index: 0);
            DocumentPageBase secondPage = CreatePageView(documentPages, index: 1);
            List<SignHereMark> firstMarks = FindMarks(firstPage);
            List<SignHereMark> secondMarks = FindMarks(secondPage);

            // when
            DrawSignature();
            Click("SignButton");

            // then
            firstMarks.Should().BeEmpty();
            Rect bounds = AbsoluteLayout.GetLayoutBounds(secondMarks.Should().ContainSingle().Subject);

            // AbsoluteLayout measures the position in the space that the mark leaves free.
            (bounds.X * (1 - bounds.Width)).Should().BeApproximately(0.5, precision: 0.001);
            (bounds.Y * (1 - bounds.Height)).Should().BeApproximately(0.25, precision: 0.001);
            bounds.Width.Should().Be(0.3);
            bounds.Height.Should().Be(0.1);
            FindMarks(secondPage).Should().BeEmpty();
        }

        private static DocumentPageBase CreatePageView(DocumentPagesBase documentPages, int index)
        {
            var pageView = (DocumentPageBase)documentPages.ItemTemplate.CreateContent();
            pageView.BindingContext = documentPages.Pages[index];

            return pageView;
        }

        private static List<SignHereMark> FindMarks(DocumentPageBase pageView) =>
            ((Grid)pageView.Content).OfType<AbsoluteLayout>().Single().OfType<SignHereMark>().ToList();

        [Fact]
        public void ShouldSayThatSigningHasNotStarted()
        {
            // given
            SigningView signingView = CreateSigningView(SigningViewState.Waiting);
            signingView.HasDocument = false;
            SetupSigningView(signingView);

            // when
            Render();

            // then
            Find<Label>("StatusText").Text.Should().Be("This document isn't ready to sign yet.");
        }
    }
}
