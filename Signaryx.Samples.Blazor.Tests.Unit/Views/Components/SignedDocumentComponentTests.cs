// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.SignedDocumentViews;
using Signaryx.Samples.Blazor.Services.Views.SignedDocumentViews;
using Signaryx.Samples.Blazor.Views.Components;

namespace Signaryx.Samples.Blazor.Tests.Unit.Views.Components
{
    public class SignedDocumentComponentTests : ComponentTests
    {
        private readonly Mock<ISignedDocumentViewService> signedDocumentViewServiceMock =
            new Mock<ISignedDocumentViewService>();

        public SignedDocumentComponentTests() =>
            Services.AddSingleton(this.signedDocumentViewServiceMock.Object);

        [Theory]
        [InlineData(PdfSignatureStatus.Valid, "has not changed since it was sealed")]
        [InlineData(PdfSignatureStatus.Invalid, "Not valid")]
        [InlineData(PdfSignatureStatus.Unconfirmed, "Can't be confirmed")]
        public async Task ShouldRenderCertificateCheckAsync(PdfSignatureStatus status, string expectedText)
        {
            // given
            var pdfSignature = new PdfSignature
            {
                SignerName = "Acme Ltd",
                Status = status
            };

            SetupSignedDocument(
                new SignedDocumentView
                {
                    Content = ReadSamplePdf(),
                    Signatures = [pdfSignature]
                });

            IRenderedComponent<SignedDocumentComponent> component = RenderComponent();

            // when
            await ClickCreateAsync(component);

            // then
            component.Find($"article.{status}").TextContent.Should().Contain(expectedText).And.Contain("Acme Ltd");
        }

        [Fact]
        public async Task ShouldSayWhenPdfHasNoCertificateSignatureAsync()
        {
            // given
            var signedDocumentView = new SignedDocumentView();
            signedDocumentView.Content = ReadSamplePdf();
            SetupSignedDocument(signedDocumentView);
            IRenderedComponent<SignedDocumentComponent> component = RenderComponent();

            // when
            await ClickCreateAsync(component);

            // then
            component.Markup.Should().Contain("This PDF has no certificate signature.");
        }

        private void SetupSignedDocument(SignedDocumentView signedDocumentView)
        {
            this.signedDocumentViewServiceMock.Setup(service =>
                service.CreateSignedDocumentViewAsync(It.IsAny<AgreementView>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(signedDocumentView);
        }

        private static async Task ClickCreateAsync(IRenderedComponent<SignedDocumentComponent> component) =>
            await FindButton(component, "Create signed PDF").ClickAsync();

        private IRenderedComponent<SignedDocumentComponent> RenderComponent()
        {
            return Render<SignedDocumentComponent>(parameters => parameters
                .Add(component => component.Agreement, CreateAgreementView()));
        }
    }
}
