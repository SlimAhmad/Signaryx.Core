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
        public async Task ShouldThrowServiceExceptionOnHashIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someCode = GetRandomString();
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
                broker.HashCodeAsync(someCode, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<string> hashCodeTask =
                this.codeService.HashCodeAsync(
                    someCode, randomCancellationToken);

            CodeServiceException actualException =
                await Assert.ThrowsAsync<CodeServiceException>(
                    hashCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.codeBrokerMock.Verify(broker =>
                broker.HashCodeAsync(someCode, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnHashIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            string someCode = GetRandomString();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.codeBrokerMock.Setup(broker =>
                broker.HashCodeAsync(someCode, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<string> hashCodeTask =
                this.codeService.HashCodeAsync(
                    someCode, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    hashCodeTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.codeBrokerMock.Verify(broker =>
                broker.HashCodeAsync(someCode, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnHashIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            string someCode = GetRandomString();

            // when
            ValueTask<string> hashCodeTask =
                this.codeService.HashCodeAsync(
                    someCode, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                hashCodeTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
