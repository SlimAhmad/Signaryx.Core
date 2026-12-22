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

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAuditTrailAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            Guid inputSigningSessionId = Guid.NewGuid();

            List<AuditEvent> retrievedAuditTrail =
                [new AuditEvent { Type = AuditEventType.SessionCreated }];

            List<AuditEvent> expectedAuditTrail = retrievedAuditTrail.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveAuditTrailAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedAuditTrail);

            // when
            List<AuditEvent> actualAuditTrail =
                await this.signingRequestCoordinationService.RetrieveAuditTrailAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualAuditTrail.Should().BeEquivalentTo(expectedAuditTrail);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveAuditTrailAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
