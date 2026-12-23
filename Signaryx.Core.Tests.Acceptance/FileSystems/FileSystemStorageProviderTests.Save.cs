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
        public async Task ShouldSaveFileAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            string inputFilePath = GetRandomFilePath();
            string expectedFileReference = inputFilePath;
            byte[] expectedContent = GetRandomContent();
            using var inputContent = new MemoryStream(buffer: expectedContent);

            // when
            string actualFileReference =
                await this.fileStorageProvider.SaveFileAsync(
                    inputFilePath, inputContent, cancellationToken);

            // then
            actualFileReference.Should().Be(expectedFileReference);
            string savedFile = GetSavedFiles().Should().ContainSingle().Subject;
            savedFile.Should().Be(Path.GetFullPath(Path.Combine(this.rootPath, inputFilePath)));
            File.ReadAllBytes(savedFile).Should().Equal(expectedContent);
        }

        [Fact]
        public async Task ShouldReplaceFileOnSaveIfFileExistsAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            string inputFilePath = GetRandomFilePath();
            byte[] expectedContent = GetRandomContent();
            using var firstContent = new MemoryStream(buffer: GetRandomContent());
            using var secondContent = new MemoryStream(buffer: expectedContent);

            await this.fileStorageProvider.SaveFileAsync(
                inputFilePath, firstContent, cancellationToken);

            // when
            await this.fileStorageProvider.SaveFileAsync(
                inputFilePath, secondContent, cancellationToken);

            // then
            string savedFile = GetSavedFiles().Should().ContainSingle().Subject;
            File.ReadAllBytes(savedFile).Should().Equal(expectedContent);
        }

        [Fact]
        public async Task ShouldKeepExistingFileIfSaveFailsAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            string inputFilePath = GetRandomFilePath();
            byte[] expectedContent = GetRandomContent();
            using var existingContent = new MemoryStream(buffer: expectedContent);
            var closedContent = new MemoryStream(buffer: GetRandomContent());
            closedContent.Dispose();

            await this.fileStorageProvider.SaveFileAsync(
                inputFilePath, existingContent, cancellationToken);

            // when
            ValueTask<string> saveFileTask =
                this.fileStorageProvider.SaveFileAsync(
                    inputFilePath, closedContent, cancellationToken);

            // then
            await Assert.ThrowsAsync<ObjectDisposedException>(saveFileTask.AsTask);
            string savedFile = GetSavedFiles().Should().ContainSingle().Subject;
            File.ReadAllBytes(savedFile).Should().Equal(expectedContent);
        }

        [Theory]
        [InlineData("../outside")]
        [InlineData("folder/../../outside")]
        [InlineData("/outside")]
        [InlineData("..")]
        [InlineData(".")]
        [InlineData("")]
        public async Task ShouldRefuseToSaveFileOutsideRootFolderAsync(string invalidFilePath)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var someContent = new MemoryStream(buffer: GetRandomContent());

            // when
            ValueTask<string> saveFileTask =
                this.fileStorageProvider.SaveFileAsync(
                    invalidFilePath, someContent, cancellationToken);

            // then
            await Assert.ThrowsAsync<UnauthorizedAccessException>(saveFileTask.AsTask);
            GetSavedFiles().Should().BeEmpty();
        }
    }
}
