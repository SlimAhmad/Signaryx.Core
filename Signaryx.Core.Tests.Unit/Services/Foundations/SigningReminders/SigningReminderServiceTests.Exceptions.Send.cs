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
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Abstractions.SigningReminders.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningReminders.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningReminders
{
    public partial class SigningReminderServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnSendIfSenderValidationErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningReminder someMessage = CreateRandomSigningReminder();
            var signingReminderSenderValidationException =
                new SigningReminderSenderValidationException(message: GetRandomString());

            signingReminderSenderValidationException.Data.Add(
                key: "ErrorCode",
                value: new List<string> { "SigningReminderSenderValidationException" });

            var refusedSigningReminderException =
                new RefusedSigningReminderException(
                    message: "Signing reminder was refused, fix the errors and try again.",
                    innerException: signingReminderSenderValidationException,
                    data: signingReminderSenderValidationException.Data);

            var expectedException =
                new SigningReminderDependencyValidationException(
                    message: "Signing reminder dependency validation error occurred, fix the errors and try again.",
                    innerException: refusedSigningReminderException);

            this.signingReminderSenderBrokerMock.Setup(broker =>
                broker.SendSigningReminderAsync(someMessage, randomCancellationToken))
                    .ThrowsAsync(signingReminderSenderValidationException);

            // when
            ValueTask<SigningReminder> sendSigningReminderTask =
                this.signingReminderService.SendSigningReminderAsync(
                    someMessage, randomCancellationToken);

            SigningReminderDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningReminderDependencyValidationException>(
                    sendSigningReminderTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingReminderSenderBrokerMock.Verify(broker =>
                broker.SendSigningReminderAsync(someMessage, randomCancellationToken),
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

            SigningReminder someMessage = CreateRandomSigningReminder();
            var signingReminderSenderDependencyException =
                new SigningReminderSenderDependencyException(message: GetRandomString());

            signingReminderSenderDependencyException.Data.Add(
                key: "ErrorCode",
                value: new List<string> { "SigningReminderSenderDependencyException" });

            var failedSigningReminderSenderException =
                new FailedSigningReminderSenderException(
                    message: "Failed signing reminder sender error occurred, contact support.",
                    innerException: signingReminderSenderDependencyException,
                    data: signingReminderSenderDependencyException.Data);

            var expectedException =
                new SigningReminderDependencyException(
                    message: "Signing reminder dependency error occurred, contact support.",
                    innerException: failedSigningReminderSenderException);

            this.signingReminderSenderBrokerMock.Setup(broker =>
                broker.SendSigningReminderAsync(someMessage, randomCancellationToken))
                    .ThrowsAsync(signingReminderSenderDependencyException);

            // when
            ValueTask<SigningReminder> sendSigningReminderTask =
                this.signingReminderService.SendSigningReminderAsync(
                    someMessage, randomCancellationToken);

            SigningReminderDependencyException actualException =
                await Assert.ThrowsAsync<SigningReminderDependencyException>(
                    sendSigningReminderTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingReminderSenderBrokerMock.Verify(broker =>
                broker.SendSigningReminderAsync(someMessage, randomCancellationToken),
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

            SigningReminder someMessage = CreateRandomSigningReminder();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutSigningReminderException =
                new TimeoutSigningReminderException(
                    message: "Failed signing reminder timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedException =
                new SigningReminderDependencyException(
                    message: "Signing reminder dependency error occurred, contact support.",
                    innerException: timeoutSigningReminderException);

            this.signingReminderSenderBrokerMock.Setup(broker =>
                broker.SendSigningReminderAsync(someMessage, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningReminder> sendSigningReminderTask =
                this.signingReminderService.SendSigningReminderAsync(
                    someMessage, randomCancellationToken);

            SigningReminderDependencyException actualException =
                await Assert.ThrowsAsync<SigningReminderDependencyException>(
                    sendSigningReminderTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingReminderSenderBrokerMock.Verify(broker =>
                broker.SendSigningReminderAsync(someMessage, randomCancellationToken),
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

            SigningReminder someMessage = CreateRandomSigningReminder();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningReminderServiceException =
                new FailedSigningReminderServiceException(
                    message: "Failed signing reminder service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningReminderServiceException(
                    message: "Signing reminder service error occurred, contact support.",
                    innerException: failedSigningReminderServiceException);

            this.signingReminderSenderBrokerMock.Setup(broker =>
                broker.SendSigningReminderAsync(someMessage, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningReminder> sendSigningReminderTask =
                this.signingReminderService.SendSigningReminderAsync(
                    someMessage, randomCancellationToken);

            SigningReminderServiceException actualException =
                await Assert.ThrowsAsync<SigningReminderServiceException>(
                    sendSigningReminderTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingReminderSenderBrokerMock.Verify(broker =>
                broker.SendSigningReminderAsync(someMessage, randomCancellationToken),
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
            SigningReminder someMessage = CreateRandomSigningReminder();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingReminderSenderBrokerMock.Setup(broker =>
                broker.SendSigningReminderAsync(someMessage, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningReminder> sendSigningReminderTask =
                this.signingReminderService.SendSigningReminderAsync(
                    someMessage, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    sendSigningReminderTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingReminderSenderBrokerMock.Verify(broker =>
                broker.SendSigningReminderAsync(someMessage, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnSendIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            SigningReminder someMessage = CreateRandomSigningReminder();

            // when
            ValueTask<SigningReminder> sendSigningReminderTask =
                this.signingReminderService.SendSigningReminderAsync(
                    someMessage, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                sendSigningReminderTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
