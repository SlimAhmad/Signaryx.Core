// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldStampSignatureFieldsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<SignatureField> inputSignatureFields = CreateRandomSignatureFields();
            var inputContent = new MemoryStream();
            var firstStampedContent = new MemoryStream();
            var secondStampedContent = new MemoryStream();
            Stream expectedContent = secondStampedContent;

            var sequence = new MockSequence();

            this.pdfServiceMock.InSequence(sequence).Setup(service =>
                service.StampPdfAsync(
                    inputContent, It.Is(SameStampAs(inputSignatureFields[0])), randomCancellationToken))
                    .ReturnsAsync(firstStampedContent);

            this.pdfServiceMock.InSequence(sequence).Setup(service =>
                service.StampPdfAsync(
                    firstStampedContent, It.Is(SameStampAs(inputSignatureFields[1])), randomCancellationToken))
                    .ReturnsAsync(secondStampedContent);

            // when
            Stream actualContent =
                await this.signatureFieldOrchestrationService.StampSignatureFieldsAsync(
                    inputContent, inputSignatureFields, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);
            inputContent.CanRead.Should().BeTrue();
            firstStampedContent.CanRead.Should().BeFalse();
            secondStampedContent.CanRead.Should().BeTrue();

            this.pdfServiceMock.Verify(service =>
                service.StampPdfAsync(
                    inputContent, It.Is(SameStampAs(inputSignatureFields[0])), randomCancellationToken),
                    Times.Once);

            this.pdfServiceMock.Verify(service =>
                service.StampPdfAsync(
                    firstStampedContent, It.Is(SameStampAs(inputSignatureFields[1])), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
