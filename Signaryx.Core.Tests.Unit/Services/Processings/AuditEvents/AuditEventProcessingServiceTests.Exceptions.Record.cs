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
using Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions;
using Signaryx.Core.Models.Services.Processings.AuditEvents.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.AuditEvents
{
    public partial class AuditEventProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnRecordIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            AuditEvent someAuditEvent = CreateRandomAuditEvent(someSigningSessionId);

            var expectedException =
                new AuditEventProcessingDependencyValidationException(
                    message: "Audit event processing dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<AuditEvent> recordAuditEventTask =
                this.auditEventProcessingService.RecordAuditEventAsync(
                    someAuditEvent, randomCancellationToken);

            AuditEventProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<AuditEventProcessingDependencyValidationException>(
                    recordAuditEventTask.AsTask);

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
        public async Task ShouldThrowDependencyExceptionOnRecordIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            AuditEvent someAuditEvent = CreateRandomAuditEvent(someSigningSessionId);

            var expectedException =
                new AuditEventProcessingDependencyException(
                    message: "Audit event processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<AuditEvent> recordAuditEventTask =
                this.auditEventProcessingService.RecordAuditEventAsync(
                    someAuditEvent, randomCancellationToken);

            AuditEventProcessingDependencyException actualException =
                await Assert.ThrowsAsync<AuditEventProcessingDependencyException>(
                    recordAuditEventTask.AsTask);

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
        public async Task ShouldThrowServiceExceptionOnRecordIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            AuditEvent someAuditEvent = CreateRandomAuditEvent(someSigningSessionId);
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
            ValueTask<AuditEvent> recordAuditEventTask =
                this.auditEventProcessingService.RecordAuditEventAsync(
                    someAuditEvent, randomCancellationToken);

            AuditEventProcessingServiceException actualException =
                await Assert.ThrowsAsync<AuditEventProcessingServiceException>(
                    recordAuditEventTask.AsTask);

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
        public async Task ShouldRethrowOperationCanceledExceptionOnRecordIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someSigningSessionId = Guid.NewGuid();
            AuditEvent someAuditEvent = CreateRandomAuditEvent(someSigningSessionId);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<AuditEvent> recordAuditEventTask =
                this.auditEventProcessingService.RecordAuditEventAsync(
                    someAuditEvent, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    recordAuditEventTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.auditEventServiceMock.Verify(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRecordIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someSigningSessionId = Guid.NewGuid();
            AuditEvent someAuditEvent = CreateRandomAuditEvent(someSigningSessionId);

            // when
            ValueTask<AuditEvent> recordAuditEventTask =
                this.auditEventProcessingService.RecordAuditEventAsync(
                    someAuditEvent, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                recordAuditEventTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRecordIfEventsKeepCollidingAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            AuditEvent someAuditEvent = CreateRandomAuditEvent(someSigningSessionId);

            var alreadyExistsAuditEventException =
                new AlreadyExistsAuditEventException(
                    message: GetRandomString(),
                    innerException: new Exception(),
                    data: new Dictionary<string, object>());

            var auditEventDependencyValidationException =
                new AuditEventDependencyValidationException(
                    message: GetRandomString(),
                    innerException: alreadyExistsAuditEventException);

            var expectedException =
                new AuditEventProcessingDependencyValidationException(
                    message: "Audit event processing dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: alreadyExistsAuditEventException);

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(() => []);

            this.auditEventServiceMock.Setup(service =>
                service.AddAuditEventAsync(It.IsAny<AuditEvent>(), randomCancellationToken))
                    .ThrowsAsync(auditEventDependencyValidationException);

            // when
            ValueTask<AuditEvent> recordAuditEventTask =
                this.auditEventProcessingService.RecordAuditEventAsync(
                    someAuditEvent, randomCancellationToken);

            AuditEventProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<AuditEventProcessingDependencyValidationException>(
                    recordAuditEventTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Exactly(3));

            this.auditEventServiceMock.Verify(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Exactly(3));

            this.auditEventServiceMock.Verify(service =>
                service.AddAuditEventAsync(It.IsAny<AuditEvent>(), randomCancellationToken),
                    Times.Exactly(3));

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
