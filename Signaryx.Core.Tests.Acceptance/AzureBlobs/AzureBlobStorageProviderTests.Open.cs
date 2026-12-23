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
        [Theory]
        [InlineData(100)]
        [InlineData(40 * 1024 * 1024)]
        public async Task ShouldOpenFileAsync(int size)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] expectedContent = GetRandomContent(size);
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
            actualContent.Position.Should().Be(0);
            using var copy = new MemoryStream();
            await actualContent.CopyToAsync(copy, cancellationToken);
            copy.ToArray().AsSpan().SequenceEqual(expectedContent).Should().BeTrue();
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
        [InlineData("/outside")]
        public async Task ShouldRefuseToOpenFileOutsideContainerAsync(string invalidFileReference)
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

        [Fact]
        public async Task ShouldThrowUnauthorizedAccessExceptionOnOpenIfAccessIsRefusedAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            // when
            ValueTask<Stream> openFileTask =
                CreateProviderWithWrongKey().OpenFileAsync(
                    GetRandomFilePath(), cancellationToken);

            // then
            await Assert.ThrowsAsync<UnauthorizedAccessException>(openFileTask.AsTask);
        }

        [Fact]
        public async Task ShouldThrowUnauthorizedAccessExceptionOnOpenIfSignInFailsAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            // when
            ValueTask<Stream> openFileTask =
                CreateProviderWithFailingSignIn().OpenFileAsync(
                    GetRandomFilePath(), cancellationToken);

            // then
            await Assert.ThrowsAsync<UnauthorizedAccessException>(openFileTask.AsTask);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        public async Task ShouldThrowIOExceptionOnOpenIfStorageIsUnreachableAsync(int maxRetries)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            // when
            ValueTask<Stream> openFileTask =
                CreateUnreachableProvider(maxRetries).OpenFileAsync(
                    GetRandomFilePath(), cancellationToken);

            // then
            await Assert.ThrowsAsync<IOException>(openFileTask.AsTask);
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnOpenIfCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Stream> openFileTask =
                this.fileStorageProvider.OpenFileAsync(
                    GetRandomFilePath(), canceledToken);

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(openFileTask.AsTask);
        }
    }
}
