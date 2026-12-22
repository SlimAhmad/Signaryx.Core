// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldSayWhetherPdfsCanBeSealedAsync(bool randomAnswer)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            bool returnedAnswer = randomAnswer;
            bool expectedAnswer = returnedAnswer;

            this.pdfServiceMock.Setup(service =>
                service.CanSealPdfsAsync(randomCancellationToken))
                    .ReturnsAsync(returnedAnswer);

            // when
            bool actualAnswer =
                await this.signatureFieldOrchestrationService.CanSealPdfsAsync(randomCancellationToken);

            // then
            actualAnswer.Should().Be(expectedAnswer);

            this.pdfServiceMock.Verify(service =>
                service.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
