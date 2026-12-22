// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Codes
{
    public partial class CodeServiceTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldVerifyCodeAsync(bool randomAnswer)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string inputCode = GetRandomString();
            string inputHash = GetRandomString();
            bool returnedAnswer = randomAnswer;
            bool expectedAnswer = returnedAnswer;

            this.codeBrokerMock.Setup(broker =>
                broker.VerifyCodeAsync(inputCode, inputHash, randomCancellationToken))
                    .ReturnsAsync(returnedAnswer);

            // when
            bool actualAnswer =
                await this.codeService.VerifyCodeAsync(
                    inputCode, inputHash, randomCancellationToken);

            // then
            actualAnswer.Should().Be(expectedAnswer);

            this.codeBrokerMock.Verify(broker =>
                broker.VerifyCodeAsync(inputCode, inputHash, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
