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
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveTrailIfIdsAreInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidTenantId = Guid.Empty;
            Guid invalidSigningSessionId = Guid.Empty;

            var invalidSigningSessionOrchestrationException =
                new InvalidSigningSessionOrchestrationException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningAction.TenantId),
                values: "Required");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningAction.SigningSessionId),
                values: "Required");

            var expectedException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionOrchestrationException);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditTrailTask =
                this.signingSessionOrchestrationService.RetrieveAuditTrailAsync(
                    invalidTenantId, invalidSigningSessionId, randomCancellationToken);

            SigningSessionOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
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
    }
}
