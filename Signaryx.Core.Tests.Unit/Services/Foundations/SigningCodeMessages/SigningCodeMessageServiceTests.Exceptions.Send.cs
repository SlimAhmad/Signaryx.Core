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
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Abstractions.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningCodeMessages.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodeMessages
{
    public partial class SigningCodeMessageServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnSendIfSenderValidationErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningCodeMessage someMessage = CreateRandomSigningCodeMessage();
            var signingCodeSenderValidationException =
                new SigningCodeSenderValidationException(message: GetRandomString());

            signingCodeSenderValidationException.Data.Add(
                "ErrorCode",
                new List<string> { "SigningCodeSenderValidationException" });

            var refusedSigningCodeMessageException =
                new RefusedSigningCodeMessageException(
                    message: "Signing code message was refused, fix the errors and try again.",
                    innerException: signingCodeSenderValidationException,
                    data: signingCodeSenderValidationException.Data);

            var expectedException =
                new SigningCodeMessageDependencyValidationException(
                    message: "Signing code message dependency validation error occurred, fix the errors and try again.",
                    innerException: refusedSigningCodeMessageException);

            this.signingCodeSenderBrokerMock.Setup(broker =>
                broker.SendSigningCodeAsync(someMessage, randomCancellationToken))
                    .ThrowsAsync(signingCodeSenderValidationException);

            // when
            ValueTask<SigningCodeMessage> sendSigningCodeMessageTask =
                this.signingCodeMessageService.SendSigningCodeMessageAsync(
                    someMessage, randomCancellationToken);

            SigningCodeMessageDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeMessageDependencyValidationException>(
                    sendSigningCodeMessageTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeSenderBrokerMock.Verify(broker =>
                broker.SendSigningCodeAsync(someMessage, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnSendIfSenderDependencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningCodeMessage someMessage = CreateRandomSigningCodeMessage();
            var signingCodeSenderDependencyException =
                new SigningCodeSenderDependencyException(message: GetRandomString());

            signingCodeSenderDependencyException.Data.Add(
                "ErrorCode",
                new List<string> { "SigningCodeSenderDependencyException" });

            var failedSigningCodeSenderException =
                new FailedSigningCodeSenderException(
                    message: "Failed signing code sender error occurred, contact support.",
                    innerException: signingCodeSenderDependencyException,
                    data: signingCodeSenderDependencyException.Data);

            var expectedException =
                new SigningCodeMessageDependencyException(
                    message: "Signing code message dependency error occurred, contact support.",
                    innerException: failedSigningCodeSenderException);

            this.signingCodeSenderBrokerMock.Setup(broker =>
                broker.SendSigningCodeAsync(someMessage, randomCancellationToken))
                    .ThrowsAsync(signingCodeSenderDependencyException);

            // when
            ValueTask<SigningCodeMessage> sendSigningCodeMessageTask =
                this.signingCodeMessageService.SendSigningCodeMessageAsync(
                    someMessage, randomCancellationToken);

            SigningCodeMessageDependencyException actualException =
                await Assert.ThrowsAsync<SigningCodeMessageDependencyException>(
                    sendSigningCodeMessageTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeSenderBrokerMock.Verify(broker =>
                broker.SendSigningCodeAsync(someMessage, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnSendIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningCodeMessage someMessage = CreateRandomSigningCodeMessage();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutSigningCodeMessageException =
                new TimeoutSigningCodeMessageException(
                    message: "Failed signing code message timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedException =
                new SigningCodeMessageDependencyException(
                    message: "Signing code message dependency error occurred, contact support.",
                    innerException: timeoutSigningCodeMessageException);

            this.signingCodeSenderBrokerMock.Setup(broker =>
                broker.SendSigningCodeAsync(someMessage, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningCodeMessage> sendSigningCodeMessageTask =
                this.signingCodeMessageService.SendSigningCodeMessageAsync(
                    someMessage, randomCancellationToken);

            SigningCodeMessageDependencyException actualException =
                await Assert.ThrowsAsync<SigningCodeMessageDependencyException>(
                    sendSigningCodeMessageTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeSenderBrokerMock.Verify(broker =>
                broker.SendSigningCodeAsync(someMessage, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnSendIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningCodeMessage someMessage = CreateRandomSigningCodeMessage();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningCodeMessageServiceException =
                new FailedSigningCodeMessageServiceException(
                    message: "Failed signing code message service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningCodeMessageServiceException(
                    message: "Signing code message service error occurred, contact support.",
                    innerException: failedSigningCodeMessageServiceException);

            this.signingCodeSenderBrokerMock.Setup(broker =>
                broker.SendSigningCodeAsync(someMessage, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningCodeMessage> sendSigningCodeMessageTask =
                this.signingCodeMessageService.SendSigningCodeMessageAsync(
                    someMessage, randomCancellationToken);

            SigningCodeMessageServiceException actualException =
                await Assert.ThrowsAsync<SigningCodeMessageServiceException>(
                    sendSigningCodeMessageTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeSenderBrokerMock.Verify(broker =>
                broker.SendSigningCodeAsync(someMessage, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnSendIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            SigningCodeMessage someMessage = CreateRandomSigningCodeMessage();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingCodeSenderBrokerMock.Setup(broker =>
                broker.SendSigningCodeAsync(someMessage, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningCodeMessage> sendSigningCodeMessageTask =
                this.signingCodeMessageService.SendSigningCodeMessageAsync(
                    someMessage, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    sendSigningCodeMessageTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingCodeSenderBrokerMock.Verify(broker =>
                broker.SendSigningCodeAsync(someMessage, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnSendIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            SigningCodeMessage someMessage = CreateRandomSigningCodeMessage();

            // when
            ValueTask<SigningCodeMessage> sendSigningCodeMessageTask =
                this.signingCodeMessageService.SendSigningCodeMessageAsync(
                    someMessage, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                sendSigningCodeMessageTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
