// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Pdfs
{
    public partial class PdfServiceTests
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

            this.pdfEngineBrokerMock.Setup(broker =>
                broker.CanSealPdfsAsync(randomCancellationToken))
                    .ReturnsAsync(returnedAnswer);

            // when
            bool actualAnswer =
                await this.pdfService.CanSealPdfsAsync(randomCancellationToken);

            // then
            actualAnswer.Should().Be(expectedAnswer);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
