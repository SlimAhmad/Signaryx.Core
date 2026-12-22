// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningSessions
{
    public partial class SigningSessionServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveByIdIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            DbException dbException = CreateDbException();
            dbException.Data.Add("ErrorCode", new List<string> { "DbException" });

            var failedStorageSigningSessionException =
                new FailedStorageSigningSessionException(
                    message: "Failed signing session storage error occurred, contact support.",
                    innerException: dbException,
                    data: dbException.Data);

            var expectedSigningSessionDependencyException =
                new SigningSessionDependencyException(
                    message: "Signing session dependency error occurred, contact support.",
                    innerException: failedStorageSigningSessionException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<SigningSession> retrieveSigningSessionByIdTask =
                this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    someSigningSessionId, randomCancellationToken);

            SigningSessionDependencyException actualSigningSessionDependencyException =
                await Assert.ThrowsAsync<SigningSessionDependencyException>(
                    retrieveSigningSessionByIdTask.AsTask);

            // then
            actualSigningSessionDependencyException.Should()
                .BeEquivalentTo(expectedSigningSessionDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedSigningSessionDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveByIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutSigningSessionException =
                new TimeoutSigningSessionException(
                    message: "Failed signing session timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedSigningSessionDependencyException =
                new SigningSessionDependencyException(
                    message: "Signing session dependency error occurred, contact support.",
                    innerException: timeoutSigningSessionException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningSession> retrieveSigningSessionByIdTask =
                this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    someSigningSessionId, randomCancellationToken);

            SigningSessionDependencyException actualSigningSessionDependencyException =
                await Assert.ThrowsAsync<SigningSessionDependencyException>(
                    retrieveSigningSessionByIdTask.AsTask);

            // then
            actualSigningSessionDependencyException.Should()
                .BeEquivalentTo(expectedSigningSessionDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningSessionDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveByIdIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningSessionServiceException =
                new FailedSigningSessionServiceException(
                    message: "Failed signing session service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSigningSessionServiceException =
                new SigningSessionServiceException(
                    message: "Signing session service error occurred, contact support.",
                    innerException: failedSigningSessionServiceException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> retrieveSigningSessionByIdTask =
                this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    someSigningSessionId, randomCancellationToken);

            SigningSessionServiceException actualSigningSessionServiceException =
                await Assert.ThrowsAsync<SigningSessionServiceException>(
                    retrieveSigningSessionByIdTask.AsTask);

            // then
            actualSigningSessionServiceException.Should()
                .BeEquivalentTo(expectedSigningSessionServiceException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningSessionServiceException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveByIdIfCanceledWhileRetrievingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someSigningSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningSession> retrieveSigningSessionByIdTask =
                this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    someSigningSessionId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSigningSessionByIdTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveByIdIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someSigningSessionId = Guid.NewGuid();

            // when
            ValueTask<SigningSession> retrieveSigningSessionByIdTask =
                this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    someSigningSessionId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSigningSessionByIdTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
