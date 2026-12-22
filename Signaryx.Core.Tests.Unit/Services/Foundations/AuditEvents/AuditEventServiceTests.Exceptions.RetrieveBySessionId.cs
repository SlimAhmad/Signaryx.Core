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
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.AuditEvents
{
    public partial class AuditEventServiceTests
    {
        [Fact]
        public async Task
            ShouldThrowCriticalDependencyExceptionOnRetrieveBySessionIdIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            DbException dbException = CreateDbException();
            dbException.Data.Add("ErrorCode", new List<string> { "DbException" });

            var failedStorageAuditEventException =
                new FailedStorageAuditEventException(
                    message: "Failed audit event storage error occurred, contact support.",
                    innerException: dbException,
                    data: dbException.Data);

            var expectedAuditEventDependencyException =
                new AuditEventDependencyException(
                    message: "Audit event dependency error occurred, contact support.",
                    innerException: failedStorageAuditEventException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditEventsBySigningSessionIdTask =
                this.auditEventService.RetrieveAuditEventsBySigningSessionIdAsync(
                    someSigningSessionId, randomCancellationToken);

            AuditEventDependencyException actualAuditEventDependencyException =
                await Assert.ThrowsAsync<AuditEventDependencyException>(
                    retrieveAuditEventsBySigningSessionIdTask.AsTask);

            // then
            actualAuditEventDependencyException.Should()
                .BeEquivalentTo(expectedAuditEventDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedAuditEventDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveBySessionIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutAuditEventException =
                new TimeoutAuditEventException(
                    message: "Failed audit event timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedAuditEventDependencyException =
                new AuditEventDependencyException(
                    message: "Audit event dependency error occurred, contact support.",
                    innerException: timeoutAuditEventException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditEventsBySigningSessionIdTask =
                this.auditEventService.RetrieveAuditEventsBySigningSessionIdAsync(
                    someSigningSessionId, randomCancellationToken);

            AuditEventDependencyException actualAuditEventDependencyException =
                await Assert.ThrowsAsync<AuditEventDependencyException>(
                    retrieveAuditEventsBySigningSessionIdTask.AsTask);

            // then
            actualAuditEventDependencyException.Should()
                .BeEquivalentTo(expectedAuditEventDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAuditEventDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveBySessionIdIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedAuditEventServiceException =
                new FailedAuditEventServiceException(
                    message: "Failed audit event service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedAuditEventServiceException =
                new AuditEventServiceException(
                    message: "Audit event service error occurred, contact support.",
                    innerException: failedAuditEventServiceException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditEventsBySigningSessionIdTask =
                this.auditEventService.RetrieveAuditEventsBySigningSessionIdAsync(
                    someSigningSessionId, randomCancellationToken);

            AuditEventServiceException actualAuditEventServiceException =
                await Assert.ThrowsAsync<AuditEventServiceException>(
                    retrieveAuditEventsBySigningSessionIdTask.AsTask);

            // then
            actualAuditEventServiceException.Should()
                .BeEquivalentTo(expectedAuditEventServiceException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAuditEventServiceException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveBySessionIdIfCanceledWhileRetrievingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someSigningSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.storageBrokerMock.Setup(broker =>
                broker.SelectAuditEventsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditEventsBySigningSessionIdTask =
                this.auditEventService.RetrieveAuditEventsBySigningSessionIdAsync(
                    someSigningSessionId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveAuditEventsBySigningSessionIdTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectAuditEventsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveBySessionIdIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someSigningSessionId = Guid.NewGuid();

            // when
            ValueTask<List<AuditEvent>> retrieveAuditEventsBySigningSessionIdTask =
                this.auditEventService.RetrieveAuditEventsBySigningSessionIdAsync(
                    someSigningSessionId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveAuditEventsBySigningSessionIdTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
