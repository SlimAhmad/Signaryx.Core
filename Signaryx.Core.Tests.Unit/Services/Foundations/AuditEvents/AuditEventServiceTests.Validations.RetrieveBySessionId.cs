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

namespace Signaryx.Core.Tests.Unit.Services.Foundations.AuditEvents
{
    public partial class AuditEventServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveBySessionIdIfSigningSessionIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidSigningSessionId = Guid.Empty;

            var invalidAuditEventException =
                new InvalidAuditEventException(
                    message: "Audit event is invalid, fix the errors and try again.");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.SigningSessionId),
                values: "Required");

            var expectedAuditEventValidationException =
                new AuditEventValidationException(
                    message: "Audit event validation error occurred, fix the errors and try again.",
                    innerException: invalidAuditEventException);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditEventsBySigningSessionIdTask =
                this.auditEventService.RetrieveAuditEventsBySigningSessionIdAsync(
                    invalidSigningSessionId, randomCancellationToken);

            AuditEventValidationException actualAuditEventValidationException =
                await Assert.ThrowsAsync<AuditEventValidationException>(
                    retrieveAuditEventsBySigningSessionIdTask.AsTask);

            // then
            actualAuditEventValidationException.Should()
                .BeEquivalentTo(expectedAuditEventValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectAuditEventsBySigningSessionIdAsync(
                    It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAuditEventValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
