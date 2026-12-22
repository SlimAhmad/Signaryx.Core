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
        [Fact]
        public async Task ShouldRetrieveFileAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string inputFileReference = GetRandomString();
            Stream readContent = CreateRandomStream();
            Stream expectedContent = readContent;

            this.fileBrokerMock.Setup(broker =>
                broker.ReadFileAsync(inputFileReference, randomCancellationToken))
                    .ReturnsAsync(readContent);

            // when
            Stream actualContent =
                await this.fileService.RetrieveFileAsync(
                    inputFileReference, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);

            this.fileBrokerMock.Verify(broker =>
                broker.ReadFileAsync(inputFileReference, randomCancellationToken),
                    Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
