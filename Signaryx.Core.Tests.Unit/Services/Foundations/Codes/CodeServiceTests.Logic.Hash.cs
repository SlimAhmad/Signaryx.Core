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
        public async Task ShouldHashCodeAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string inputCode = GetRandomString();
            string computedHash = GetRandomString();
            string expectedHash = computedHash;

            this.codeBrokerMock.Setup(broker =>
                broker.HashCodeAsync(inputCode, randomCancellationToken))
                    .ReturnsAsync(computedHash);

            // when
            string actualHash =
                await this.codeService.HashCodeAsync(
                    inputCode, randomCancellationToken);

            // then
            actualHash.Should().Be(expectedHash);

            this.codeBrokerMock.Verify(broker =>
                broker.HashCodeAsync(inputCode, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
