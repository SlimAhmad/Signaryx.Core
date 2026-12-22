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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAuditTrailAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession();
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;

            List<AuditEvent> retrievedAuditTrail =
                [new AuditEvent { Type = AuditEventType.SessionCreated }];

            List<AuditEvent> expectedAuditTrail = retrievedAuditTrail.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.auditEventProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveAuditTrailAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedAuditTrail);

            // when
            List<AuditEvent> actualAuditTrail =
                await this.signingSessionOrchestrationService.RetrieveAuditTrailAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualAuditTrail.Should().BeEquivalentTo(expectedAuditTrail);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.auditEventProcessingServiceMock.Verify(service =>
                service.RetrieveAuditTrailAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
