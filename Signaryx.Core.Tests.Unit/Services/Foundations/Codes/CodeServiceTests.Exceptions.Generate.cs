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
        public async Task ShouldThrowServiceExceptionOnGenerateIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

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
                broker.GenerateCodeAsync(randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<string> generateCodeTask =
                this.codeService.GenerateCodeAsync(randomCancellationToken);

            CodeServiceException actualException =
                await Assert.ThrowsAsync<CodeServiceException>(
                    generateCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.codeBrokerMock.Verify(broker =>
                broker.GenerateCodeAsync(randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnGenerateIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.codeBrokerMock.Setup(broker =>
                broker.GenerateCodeAsync(inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<string> generateCodeTask =
                this.codeService.GenerateCodeAsync(inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    generateCodeTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.codeBrokerMock.Verify(broker =>
                broker.GenerateCodeAsync(inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnGenerateIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<string> generateCodeTask =
                this.codeService.GenerateCodeAsync(canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                generateCodeTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
