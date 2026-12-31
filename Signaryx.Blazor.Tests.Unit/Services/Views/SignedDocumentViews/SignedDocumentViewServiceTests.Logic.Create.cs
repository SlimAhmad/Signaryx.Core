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
using Signaryx.Blazor.Models.Views.SignedDocumentViews;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.SignedDocumentViews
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
            SigningSession signingSession = CreateSigningSession(SigningSessionStatus.Completed, providerName);
            Guid inputTenantId = signingSession.TenantId;
            Guid inputSigningSessionId = signingSession.Id;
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
                Id = signedDocument.Id,
                Name = signedDocument.Name,
                Version = signedDocument.Version,
                Hash = signedDocument.Hash,
                Content = signedContent,
                Signatures = pdfSignatures
            };

            SetupSigningSession(signingSession);

            this.signaryxBrokerMock.Setup(broker =>
                broker.CreateSignedDocumentAsync(inputTenantId, inputSigningSessionId, cancellationToken))
                    .ReturnsAsync(signedDocument);

            this.signaryxBrokerMock.Setup(broker =>
                broker.CreateProviderSignedDocumentAsync(inputTenantId, inputSigningSessionId, cancellationToken))
                    .ReturnsAsync(signedDocument);

            this.signaryxBrokerMock.Setup(broker =>
                broker.CheckDocumentSignaturesAsync(inputTenantId, signedDocument.Id, cancellationToken))
                    .ReturnsAsync(pdfSignatures);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentContentAsync(signedDocument, cancellationToken))
                    .ReturnsAsync(new MemoryStream(signedContent));

            // when
            SignedDocumentView actualSignedDocumentView =
                await this.signedDocumentViewService.CreateSignedDocumentViewAsync(
                    inputTenantId, inputSigningSessionId, cancellationToken);

            // then
            actualSignedDocumentView.Should().BeEquivalentTo(expectedSignedDocumentView);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(inputTenantId, inputSigningSessionId, cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CreateSignedDocumentAsync(inputTenantId, inputSigningSessionId, cancellationToken),
                    providerName is null ? Times.Once : Times.Never);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CreateProviderSignedDocumentAsync(inputTenantId, inputSigningSessionId, cancellationToken),
                    providerName is null ? Times.Never : Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CheckDocumentSignaturesAsync(inputTenantId, signedDocument.Id, cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentContentAsync(signedDocument, cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private void SetupSigningSession(SigningSession signingSession)
        {
            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(signingSession);
        }

        private static SigningSession CreateSigningSession(SigningSessionStatus status, string providerName = null)
        {
            return new SigningSession
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                Status = status,
                ProviderName = providerName
            };
        }
    }
}
