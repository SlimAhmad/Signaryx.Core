// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
                    message: "Audit event processing dependency validation error occurred, fix the errors and try again.",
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
    }
}
