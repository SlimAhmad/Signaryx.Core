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
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveByStatusIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            SigningSessionStatus someStatus = SigningSessionStatus.InProgress;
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
                broker.SelectSigningSessionsByStatusAsync(someTenantId, someStatus, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsByStatusTask =
                this.signingSessionService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken);

            SigningSessionDependencyException actualSigningSessionDependencyException =
                await Assert.ThrowsAsync<SigningSessionDependencyException>(
                    retrieveSigningSessionsByStatusTask.AsTask);

            // then
            actualSigningSessionDependencyException.Should()
                .BeEquivalentTo(expectedSigningSessionDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionsByStatusAsync(someTenantId, someStatus, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnRetrieveByStatusIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            SigningSessionStatus someStatus = SigningSessionStatus.InProgress;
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
                broker.SelectSigningSessionsByStatusAsync(someTenantId, someStatus, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsByStatusTask =
                this.signingSessionService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken);

            SigningSessionDependencyException actualSigningSessionDependencyException =
                await Assert.ThrowsAsync<SigningSessionDependencyException>(
                    retrieveSigningSessionsByStatusTask.AsTask);

            // then
            actualSigningSessionDependencyException.Should()
                .BeEquivalentTo(expectedSigningSessionDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionsByStatusAsync(someTenantId, someStatus, randomCancellationToken),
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
        public async Task ShouldThrowServiceExceptionOnRetrieveByStatusIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            SigningSessionStatus someStatus = SigningSessionStatus.InProgress;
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
                broker.SelectSigningSessionsByStatusAsync(someTenantId, someStatus, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsByStatusTask =
                this.signingSessionService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken);

            SigningSessionServiceException actualSigningSessionServiceException =
                await Assert.ThrowsAsync<SigningSessionServiceException>(
                    retrieveSigningSessionsByStatusTask.AsTask);

            // then
            actualSigningSessionServiceException.Should()
                .BeEquivalentTo(expectedSigningSessionServiceException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionsByStatusAsync(someTenantId, someStatus, randomCancellationToken),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveByStatusIfCanceledWhileRetrievingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someTenantId = Guid.NewGuid();
            SigningSessionStatus someStatus = SigningSessionStatus.InProgress;
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionsByStatusAsync(someTenantId, someStatus, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsByStatusTask =
                this.signingSessionService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSigningSessionsByStatusTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionsByStatusAsync(someTenantId, someStatus, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveByStatusIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            SigningSessionStatus someStatus = SigningSessionStatus.InProgress;

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsByStatusTask =
                this.signingSessionService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSigningSessionsByStatusTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
