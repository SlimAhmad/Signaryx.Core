// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Files
{
    public partial class FileServiceTests
    {
        [Theory]
        [MemberData(nameof(ValidStreams), DisableDiscoveryEnumeration = true)]
        public async Task ShouldAddFileAsync(Stream validStream)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string randomFilePath = GetRandomString();
            string inputFilePath = randomFilePath;
            Stream inputContent = validStream;
            string randomFileReference = GetRandomString();
            string writtenFileReference = randomFileReference;
            string expectedFileReference = writtenFileReference;

            this.fileBrokerMock.Setup(broker =>
                broker.WriteFileAsync(inputFilePath, inputContent, randomCancellationToken))
                    .ReturnsAsync(writtenFileReference);

            // when
            string actualFileReference =
                await this.fileService.AddFileAsync(
                    inputFilePath, inputContent, randomCancellationToken);

            // then
            actualFileReference.Should().Be(expectedFileReference);

            this.fileBrokerMock.Verify(broker =>
                broker.WriteFileAsync(inputFilePath, inputContent, randomCancellationToken),
                    Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
