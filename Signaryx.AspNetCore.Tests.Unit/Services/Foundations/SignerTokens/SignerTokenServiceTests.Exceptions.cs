// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens.Exceptions;
using Xeptions;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Foundations.SignerTokens
{
    public partial class SignerTokenServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfTokenIsRefusedAndLogItAsync()
        {
            // given
            var cryptographicException = new CryptographicException(Guid.NewGuid().ToString());

            var expectedException =
                new SignerTokenDependencyValidationException(
                    message: "Signer token dependency validation error occurred, fix the errors and try again.",
                    innerException: new InvalidSignerTokenException(
                        message: "Signer token is not valid or has expired.",
                        innerException: cryptographicException,
                        data: cryptographicException.Data));

            this.protectionBrokerMock.Setup(broker =>
                broker.UnprotectAsync(It.IsAny<string>(), TestToken))
                    .ThrowsAsync(cryptographicException);

            // when
            var actualException = await Assert.ThrowsAsync<SignerTokenDependencyValidationException>(
                () => this.signerTokenService.RetrieveSignerByTokenAsync("some token", TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var thrownException = new Exception(Guid.NewGuid().ToString());

            var expectedException =
                new SignerTokenServiceException(
                    message: "Signer token service error occurred, contact support.",
                    innerException: new FailedSignerTokenServiceException(
                        message: "Failed signer token service error occurred, contact support.",
                        innerException: thrownException,
                        data: thrownException.Data));

            this.protectionBrokerMock.Setup(broker =>
                broker.ProtectAsync(It.IsAny<string>(), It.IsAny<DateTimeOffset>(), TestToken))
                    .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SignerTokenServiceException>(
                () => this.signerTokenService.AddSignerTokenAsync(
                    CreateRandomSigner(), DateTimeOffset.UtcNow, TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Signer> canceledTask =
                this.signerTokenService.RetrieveSignerByTokenAsync("some token", canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                canceledTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
