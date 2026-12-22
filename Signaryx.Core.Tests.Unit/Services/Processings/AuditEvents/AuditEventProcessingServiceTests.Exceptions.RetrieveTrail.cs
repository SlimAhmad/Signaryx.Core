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
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Processings.AuditEvents.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.AuditEvents
{
    public partial class AuditEventProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveTrailIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new AuditEventProcessingDependencyValidationException(
                    message: "Audit event processing dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditTrailTask =
                this.auditEventProcessingService.RetrieveAuditTrailAsync(
                    someSigningSessionId, randomCancellationToken);

            AuditEventProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<AuditEventProcessingDependencyValidationException>(
                    retrieveAuditTrailTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.auditEventServiceMock.Verify(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveTrailIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new AuditEventProcessingDependencyException(
                    message: "Audit event processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditTrailTask =
                this.auditEventProcessingService.RetrieveAuditTrailAsync(
                    someSigningSessionId, randomCancellationToken);

            AuditEventProcessingDependencyException actualException =
                await Assert.ThrowsAsync<AuditEventProcessingDependencyException>(
                    retrieveAuditTrailTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.auditEventServiceMock.Verify(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveTrailIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedAuditEventProcessingServiceException =
                new FailedAuditEventProcessingServiceException(
                    message: "Failed audit event processing service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new AuditEventProcessingServiceException(
                    message: "Audit event processing service error occurred, contact support.",
                    innerException: failedAuditEventProcessingServiceException);

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditTrailTask =
                this.auditEventProcessingService.RetrieveAuditTrailAsync(
                    someSigningSessionId, randomCancellationToken);

            AuditEventProcessingServiceException actualException =
                await Assert.ThrowsAsync<AuditEventProcessingServiceException>(
                    retrieveAuditTrailTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.auditEventServiceMock.Verify(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveTrailIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someSigningSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditTrailTask =
                this.auditEventProcessingService.RetrieveAuditTrailAsync(
                    someSigningSessionId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveAuditTrailTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.auditEventServiceMock.Verify(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveTrailIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someSigningSessionId = Guid.NewGuid();

            // when
            ValueTask<List<AuditEvent>> retrieveAuditTrailTask =
                this.auditEventProcessingService.RetrieveAuditTrailAsync(
                    someSigningSessionId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveAuditTrailTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
