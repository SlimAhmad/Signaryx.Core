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

namespace Signaryx.Core.Tests.Unit.Services.Processings.AuditEvents
{
    public partial class AuditEventProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveTrailIfSigningSessionIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidSigningSessionId = Guid.Empty;

            var invalidAuditEventProcessingException =
                new InvalidAuditEventProcessingException(
                    message: "Audit event is invalid, fix the errors and try again.");

            invalidAuditEventProcessingException.AddData(
                key: nameof(AuditEvent.SigningSessionId),
                values: "Required");

            var expectedException =
                new AuditEventProcessingValidationException(
                    message: "Audit event processing validation error occurred, fix the errors and try again.",
                    innerException: invalidAuditEventProcessingException);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditTrailTask =
                this.auditEventProcessingService.RetrieveAuditTrailAsync(
                    invalidSigningSessionId, randomCancellationToken);

            AuditEventProcessingValidationException actualException =
                await Assert.ThrowsAsync<AuditEventProcessingValidationException>(
                    retrieveAuditTrailTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(AuditTrailChanges), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnRetrieveTrailIfTrailWasChangedAndLogItAsync(
            Action<List<AuditEvent>> changeAuditTrail,
            int brokenPosition)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            List<AuditEvent> changedAuditTrail = CreateAuditTrail(someSigningSessionId);
            changeAuditTrail(changedAuditTrail);

            var invalidAuditEventProcessingException =
                new InvalidAuditEventProcessingException(
                    message: "Audit event is invalid, fix the errors and try again.");

            invalidAuditEventProcessingException.AddData(
                key: nameof(AuditEvent.Hash),
                values: $"Event {brokenPosition} does not match what was recorded");

            var expectedException =
                new AuditEventProcessingValidationException(
                    message: "Audit event processing validation error occurred, fix the errors and try again.",
                    innerException: invalidAuditEventProcessingException);

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(changedAuditTrail);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditTrailTask =
                this.auditEventProcessingService.RetrieveAuditTrailAsync(
                    someSigningSessionId, randomCancellationToken);

            AuditEventProcessingValidationException actualException =
                await Assert.ThrowsAsync<AuditEventProcessingValidationException>(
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
    }
}
