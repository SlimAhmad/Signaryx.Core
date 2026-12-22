// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Hashes
{
    public partial class HashServiceTests
    {
        [Theory]
        [MemberData(nameof(ValidStreams), DisableDiscoveryEnumeration = true)]
        public async Task ShouldGenerateHashAsync(Stream validStream)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream inputContent = validStream;
            string randomHash = GetRandomString();
            string computedHash = randomHash;
            string expectedHash = computedHash;

            this.hashBrokerMock.Setup(broker =>
                broker.ComputeSha256HashAsync(inputContent, randomCancellationToken))
                    .ReturnsAsync(computedHash);

            // when
            string actualHash =
                await this.hashService.GenerateHashAsync(
                    inputContent, randomCancellationToken);

            // then
            actualHash.Should().Be(expectedHash);

            this.hashBrokerMock.Verify(broker =>
                broker.ComputeSha256HashAsync(inputContent, randomCancellationToken),
                    Times.Once);

            this.hashBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
