// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Hashes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Hashes
{
    public partial class HashServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnGenerateIfContentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream nullContent = null;

            var nullHashContentException =
                new NullHashContentException(
                    message: "Hash content is null.");

            var expectedHashValidationException =
                new HashValidationException(
                    message: "Hash validation error occurred, fix the errors and try again.",
                    innerException: nullHashContentException);

            // when
            ValueTask<string> generateHashTask =
                this.hashService.GenerateHashAsync(
                    nullContent, randomCancellationToken);

            HashValidationException actualHashValidationException =
                await Assert.ThrowsAsync<HashValidationException>(
                    generateHashTask.AsTask);

            // then
            actualHashValidationException.Should()
                .BeEquivalentTo(expectedHashValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedHashValidationException))),
                        Times.Once);

            this.hashBrokerMock.Verify(broker =>
                broker.ComputeSha256HashAsync(
                    It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.VerifyNoOtherCalls();
            this.hashBrokerMock.VerifyNoOtherCalls();
        }
    }
}
