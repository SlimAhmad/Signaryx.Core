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
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfFileReferenceIsInvalidAndLogItAsync(
            string invalidFileReference)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidFileException =
                new InvalidFileException(
                    message: "File is invalid, fix the errors and try again.");

            invalidFileException.AddData(
                key: "fileReference",
                values: "Required");

            var expectedFileValidationException =
                new FileValidationException(
                    message: "File validation error occurred, fix the errors and try again.",
                    innerException: invalidFileException);

            // when
            ValueTask<Stream> retrieveFileTask =
                this.fileService.RetrieveFileAsync(
                    invalidFileReference, randomCancellationToken);

            FileValidationException actualFileValidationException =
                await Assert.ThrowsAsync<FileValidationException>(
                    retrieveFileTask.AsTask);

            // then
            actualFileValidationException.Should()
                .BeEquivalentTo(expectedFileValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFileValidationException))),
                        Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
