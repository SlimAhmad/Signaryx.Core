// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;

namespace Signaryx.Core.Tests.Unit.Services.Processings.AuditEvents
{
    public partial class AuditEventProcessingServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAuditTrailInOrderAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();
            List<AuditEvent> auditTrail = CreateAuditTrail(inputSigningSessionId);
            List<AuditEvent> retrievedAuditEvents = auditTrail.AsEnumerable().Reverse().ToList();
            List<AuditEvent> expectedAuditTrail = auditTrail.DeepClone();

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedAuditEvents);

            // when
            List<AuditEvent> actualAuditTrail =
                await this.auditEventProcessingService.RetrieveAuditTrailAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualAuditTrail.Should().BeEquivalentTo(
                expectedAuditTrail, options => options.WithStrictOrdering());

            this.auditEventServiceMock.Verify(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
