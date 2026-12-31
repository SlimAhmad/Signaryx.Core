// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Blazor.Models.Views.SignedDocumentViews;
using Signaryx.Blazor.Services.Views.SignedDocumentViews;
using Signaryx.Blazor.Views.Components;

namespace Signaryx.Blazor.Tests.Unit.Views.Components
{
    public class SignedDocumentComponentTests : ComponentTests
    {
        private readonly Mock<ISignedDocumentViewService> signedDocumentViewServiceMock =
            new Mock<ISignedDocumentViewService>();

        private readonly Guid tenantId = Guid.NewGuid();
        private readonly Guid signingSessionId = Guid.NewGuid();
        private SignedDocumentView createdSignedDocumentView;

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

            SignedDocumentView signedDocumentView = SetupSignedDocument(pdfSignature);
            IRenderedComponent<SignedDocumentComponent> component = RenderComponent();

            // when
            await FindButton(component, "Create signed PDF").ClickAsync();

            // then
            component.Find($"article.{status}").TextContent.Should().Contain(expectedText).And.Contain("Acme Ltd");
            component.Find("a[download]").GetAttribute("download").Should().Be(signedDocumentView.Name);
            this.createdSignedDocumentView.Should().BeSameAs(signedDocumentView);
        }

        [Fact]
        public async Task ShouldSayWhenPdfHasNoCertificateSignatureAsync()
        {
            // given
            SetupSignedDocument();
            IRenderedComponent<SignedDocumentComponent> component = RenderComponent();

            // when
            await FindButton(component, "Create signed PDF").ClickAsync();

            // then
            component.Markup.Should().Contain("This PDF has no certificate signature.");
        }

        [Fact]
        public async Task ShouldRenderErrorsIfNotEveryoneSignedAsync()
        {
            // given
            this.signedDocumentViewServiceMock.Setup(service =>
                service.CreateSignedDocumentViewAsync(
                    this.tenantId, this.signingSessionId, It.IsAny<CancellationToken>()))
                        .ThrowsAsync(CreateRefusal("Status", "Not everyone signed yet"));

            IRenderedComponent<SignedDocumentComponent> component = RenderComponent();

            // when
            await FindButton(component, "Create signed PDF").ClickAsync();

            // then
            component.Find("[role=alert]").TextContent.Should().Contain("Not everyone signed yet");
            this.createdSignedDocumentView.Should().BeNull();
        }

        private SignedDocumentView SetupSignedDocument(params PdfSignature[] pdfSignatures)
        {
            var signedDocumentView = new SignedDocumentView
            {
                Name = "Offer letter.pdf",
                Content = ReadSamplePdf(),
                Signatures = [.. pdfSignatures]
            };

            this.signedDocumentViewServiceMock.Setup(service =>
                service.CreateSignedDocumentViewAsync(
                    this.tenantId, this.signingSessionId, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(signedDocumentView);

            return signedDocumentView;
        }

        private IRenderedComponent<SignedDocumentComponent> RenderComponent()
        {
            return Render<SignedDocumentComponent>(parameters => parameters
                .Add(component => component.TenantId, this.tenantId)
                .Add(component => component.SigningSessionId, this.signingSessionId)
                .Add(component => component.OnCreated, document => this.createdSignedDocumentView = document));
        }
    }
}
