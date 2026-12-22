// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Files.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Files
{
    public partial class FileServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfContentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someFilePath = GetRandomString();
            Stream nullContent = null;

            var nullFileContentException =
                new NullFileContentException(
                    message: "File content is null.");

            var expectedFileValidationException =
                new FileValidationException(
                    message: "File validation error occurred, fix the errors and try again.",
                    innerException: nullFileContentException);

            // when
            ValueTask<string> addFileTask =
                this.fileService.AddFileAsync(
                    someFilePath, nullContent, randomCancellationToken);

            FileValidationException actualFileValidationException =
                await Assert.ThrowsAsync<FileValidationException>(
                    addFileTask.AsTask);

            // then
            actualFileValidationException.Should()
                .BeEquivalentTo(expectedFileValidationException);

            this.fileBrokerMock.Verify(broker =>
                broker.WriteFileAsync(
                    It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFileValidationException))),
                        Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
