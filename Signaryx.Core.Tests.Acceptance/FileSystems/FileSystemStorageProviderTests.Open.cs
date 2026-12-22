// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;

namespace Signaryx.Core.Tests.Acceptance.FileSystems
{
    public partial class FileSystemStorageProviderTests
    {
        [Fact]
        public async Task ShouldOpenFileAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] expectedContent = GetRandomContent();
            using var inputContent = new MemoryStream(buffer: expectedContent);

            string inputFileReference =
                await this.fileStorageProvider.SaveFileAsync(
                    GetRandomFilePath(), inputContent, cancellationToken);

            // when
            await using Stream actualContent =
                await this.fileStorageProvider.OpenFileAsync(
                    inputFileReference, cancellationToken);

            // then
            actualContent.CanSeek.Should().BeTrue();
            using var copy = new MemoryStream();
            await actualContent.CopyToAsync(copy, cancellationToken);
            copy.ToArray().Should().Equal(expectedContent);
        }

        [Fact]
        public async Task ShouldThrowIOExceptionOnOpenIfFileIsMissingAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            // when
            ValueTask<Stream> openFileTask =
                this.fileStorageProvider.OpenFileAsync(
                    GetRandomFilePath(), cancellationToken);

            // then
            await Assert.ThrowsAnyAsync<IOException>(openFileTask.AsTask);
        }

        [Theory]
        [InlineData("../outside")]
        [InlineData("/etc/hostname")]
        public async Task ShouldRefuseToOpenFileOutsideRootFolderAsync(string invalidFileReference)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            // when
            ValueTask<Stream> openFileTask =
                this.fileStorageProvider.OpenFileAsync(
                    invalidFileReference, cancellationToken);

            // then
            await Assert.ThrowsAsync<UnauthorizedAccessException>(openFileTask.AsTask);
        }
    }
}
