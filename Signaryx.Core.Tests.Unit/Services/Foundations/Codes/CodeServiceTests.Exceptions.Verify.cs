// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Codes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Codes
{
    public partial class CodeServiceTests
    {
        [Fact]
        public async Task ShouldThrowServiceExceptionOnVerifyIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someCode = GetRandomString();
            string someHash = GetRandomString();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedCodeServiceException =
                new FailedCodeServiceException(
                    message: "Failed code service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new CodeServiceException(
                    message: "Code service error occurred, contact support.",
                    innerException: failedCodeServiceException);

            this.codeBrokerMock.Setup(broker =>
                broker.VerifyCodeAsync(someCode, someHash, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<bool> verifyCodeTask =
                this.codeService.VerifyCodeAsync(
                    someCode, someHash, randomCancellationToken);

            CodeServiceException actualException =
                await Assert.ThrowsAsync<CodeServiceException>(
                    verifyCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.codeBrokerMock.Verify(broker =>
                broker.VerifyCodeAsync(someCode, someHash, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnVerifyIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            string someCode = GetRandomString();
            string someHash = GetRandomString();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.codeBrokerMock.Setup(broker =>
                broker.VerifyCodeAsync(someCode, someHash, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<bool> verifyCodeTask =
                this.codeService.VerifyCodeAsync(
                    someCode, someHash, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    verifyCodeTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.codeBrokerMock.Verify(broker =>
                broker.VerifyCodeAsync(someCode, someHash, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnVerifyIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            string someCode = GetRandomString();
            string someHash = GetRandomString();

            // when
            ValueTask<bool> verifyCodeTask =
                this.codeService.VerifyCodeAsync(
                    someCode, someHash, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                verifyCodeTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
