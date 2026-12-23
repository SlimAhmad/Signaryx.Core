// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;

namespace Signaryx.Core.Tests.Acceptance.AzureBlobs
{
    public partial class AzureBlobStorageProviderTests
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
            (await GetSavedFilesAsync(cancellationToken)).Should().Equal(inputFilePath);

            (await ReadSavedFileAsync(inputFilePath, cancellationToken))
                .Should().Equal(expectedContent);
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
            (await GetSavedFilesAsync(cancellationToken)).Should().Equal(inputFilePath);

            (await ReadSavedFileAsync(inputFilePath, cancellationToken))
                .Should().Equal(expectedContent);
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

            (await ReadSavedFileAsync(inputFilePath, cancellationToken))
                .Should().Equal(expectedContent);
        }

        [Theory]
        [InlineData("../outside")]
        [InlineData("folder/../../outside")]
        [InlineData("folder/./file")]
        [InlineData("folder//file")]
        [InlineData("folder/")]
        [InlineData("..\\outside")]
        [InlineData("/outside")]
        [InlineData("..")]
        [InlineData(".")]
        [InlineData("")]
        public async Task ShouldRefuseToSaveFileOutsideContainerAsync(string invalidFilePath)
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
            (await GetSavedFilesAsync(cancellationToken)).Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldThrowUnauthorizedAccessExceptionOnSaveIfAccessIsRefusedAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var someContent = new MemoryStream(buffer: GetRandomContent());

            // when
            ValueTask<string> saveFileTask =
                CreateProviderWithWrongKey().SaveFileAsync(
                    GetRandomFilePath(), someContent, cancellationToken);

            // then
            await Assert.ThrowsAsync<UnauthorizedAccessException>(saveFileTask.AsTask);
        }

        [Fact]
        public async Task ShouldThrowIOExceptionOnSaveIfContainerIsMissingAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var someContent = new MemoryStream(buffer: GetRandomContent());
            await this.blobContainerClient.DeleteAsync(cancellationToken: cancellationToken);

            // when
            ValueTask<string> saveFileTask =
                this.fileStorageProvider.SaveFileAsync(
                    GetRandomFilePath(), someContent, cancellationToken);

            // then
            await Assert.ThrowsAsync<IOException>(saveFileTask.AsTask);
        }

        [Fact]
        public async Task ShouldThrowUnauthorizedAccessExceptionOnSaveIfSignInFailsAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var someContent = new MemoryStream(buffer: GetRandomContent());

            // when
            ValueTask<string> saveFileTask =
                CreateProviderWithFailingSignIn().SaveFileAsync(
                    GetRandomFilePath(), someContent, cancellationToken);

            // then
            await Assert.ThrowsAsync<UnauthorizedAccessException>(saveFileTask.AsTask);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        public async Task ShouldThrowIOExceptionOnSaveIfStorageIsUnreachableAsync(int maxRetries)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var someContent = new MemoryStream(buffer: GetRandomContent());

            // when
            ValueTask<string> saveFileTask =
                CreateUnreachableProvider(maxRetries).SaveFileAsync(
                    GetRandomFilePath(), someContent, cancellationToken);

            // then
            await Assert.ThrowsAsync<IOException>(saveFileTask.AsTask);
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnSaveIfCanceledAsync()
        {
            // given
            using var someContent = new MemoryStream(buffer: GetRandomContent());
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<string> saveFileTask =
                this.fileStorageProvider.SaveFileAsync(
                    GetRandomFilePath(), someContent, canceledToken);

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(saveFileTask.AsTask);
        }
    }
}
