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
        [Fact]
        public async Task ShouldGenerateCodeAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string generatedCode = GetRandomString();
            string expectedCode = generatedCode;

            this.codeBrokerMock.Setup(broker =>
                broker.GenerateCodeAsync(randomCancellationToken))
                    .ReturnsAsync(generatedCode);

            // when
            string actualCode =
                await this.codeService.GenerateCodeAsync(randomCancellationToken);

            // then
            actualCode.Should().Be(expectedCode);

            this.codeBrokerMock.Verify(broker =>
                broker.GenerateCodeAsync(randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
