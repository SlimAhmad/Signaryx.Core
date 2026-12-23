// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Samples.Blazor.Models.Tenants;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.SignedDocumentViews;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.SignedDocumentViews
{
    public partial class SignedDocumentViewServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("DocuSeal")]
        public async Task ShouldCreateSignedDocumentViewAsync(string providerName)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            AgreementView inputAgreementView = CreateAgreementView(providerName);
            byte[] signedContent = Guid.NewGuid().ToByteArray();
            List<PdfSignature> pdfSignatures = [new PdfSignature()];

            var signedDocument = new Document
            {
                Id = Guid.NewGuid(),
                Version = 2,
                Name = GetRandomString(),
                Hash = GetRandomString()
            };

            var expectedSignedDocumentView = new SignedDocumentView
            {
                Name = signedDocument.Name,
                Version = signedDocument.Version,
                Hash = signedDocument.Hash,
                Content = signedContent,
                Signatures = pdfSignatures
            };

            this.signaryxBrokerMock.Setup(broker =>
                broker.CreateSignedDocumentAsync(SampleTenant.Id, inputAgreementView.Id, cancellationToken))
                    .ReturnsAsync(signedDocument);

            this.signaryxBrokerMock.Setup(broker =>
                broker.CreateProviderSignedDocumentAsync(
                    SampleTenant.Id, inputAgreementView.Id, cancellationToken))
                        .ReturnsAsync(signedDocument);

            this.signaryxBrokerMock.Setup(broker =>
                broker.CheckDocumentSignaturesAsync(SampleTenant.Id, signedDocument.Id, cancellationToken))
                    .ReturnsAsync(pdfSignatures);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentContentAsync(signedDocument, cancellationToken))
                    .ReturnsAsync(new MemoryStream(signedContent));

            // when
            SignedDocumentView actualSignedDocumentView =
                await this.signedDocumentViewService.CreateSignedDocumentViewAsync(
                    inputAgreementView, cancellationToken);

            // then
            actualSignedDocumentView.Should().BeEquivalentTo(expectedSignedDocumentView);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CreateSignedDocumentAsync(SampleTenant.Id, inputAgreementView.Id, cancellationToken),
                    providerName is null ? Times.Once : Times.Never);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CreateProviderSignedDocumentAsync(
                    SampleTenant.Id, inputAgreementView.Id, cancellationToken),
                        providerName is null ? Times.Never : Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CheckDocumentSignaturesAsync(SampleTenant.Id, signedDocument.Id, cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentContentAsync(signedDocument, cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
