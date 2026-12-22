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
using Force.DeepCloner;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningCompletions
{
    public partial class SigningCompletionCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldCheckDocumentSignaturesAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateCompletedSigningSession();
            Document retrievedDocument = CreateRandomDocument(someSigningSession);
            Guid inputTenantId = retrievedDocument.TenantId;
            Guid inputDocumentId = retrievedDocument.Id;
            var retrievedContent = new MemoryStream();
            List<PdfSignature> foundPdfSignatures = [new PdfSignature { FieldName = GetRandomString() }];
            List<PdfSignature> expectedPdfSignatures = foundPdfSignatures.DeepClone();

            var sequence = new MockSequence();

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(inputDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken))
                    .ReturnsAsync(retrievedContent);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CheckPdfSignaturesAsync(retrievedContent, randomCancellationToken))
                    .ReturnsAsync(foundPdfSignatures);

            // when
            List<PdfSignature> actualPdfSignatures =
                await this.signingCompletionCoordinationService.CheckDocumentSignaturesAsync(
                    inputTenantId, inputDocumentId, randomCancellationToken);

            // then
            actualPdfSignatures.Should().BeEquivalentTo(expectedPdfSignatures);
            retrievedContent.CanRead.Should().BeFalse();

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(inputDocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.CheckPdfSignaturesAsync(retrievedContent, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
