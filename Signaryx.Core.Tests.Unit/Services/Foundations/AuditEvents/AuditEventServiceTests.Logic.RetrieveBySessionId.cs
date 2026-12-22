// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.AuditEvents
{
    public partial class AuditEventServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAuditEventsBySigningSessionIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();

            List<AuditEvent> randomAuditEvents =
            [
                CreateRandomAuditEvent(GetRandomDateTimeOffset()),
                CreateRandomAuditEvent(GetRandomDateTimeOffset())
            ];

            List<AuditEvent> selectedAuditEvents = randomAuditEvents;
            List<AuditEvent> expectedAuditEvents = selectedAuditEvents.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectAuditEventsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(selectedAuditEvents);

            // when
            List<AuditEvent> actualAuditEvents =
                await this.auditEventService.RetrieveAuditEventsBySigningSessionIdAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualAuditEvents.Should().BeEquivalentTo(expectedAuditEvents);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectAuditEventsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
