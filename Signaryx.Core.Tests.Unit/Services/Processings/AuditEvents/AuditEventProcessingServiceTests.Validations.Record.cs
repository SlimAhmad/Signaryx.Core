// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions;
using Signaryx.Core.Models.Services.Processings.AuditEvents.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.AuditEvents
{
    public partial class AuditEventProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRecordIfAuditEventIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            AuditEvent nullAuditEvent = null;

            var nullAuditEventProcessingException =
                new NullAuditEventProcessingException(
                    message: "Audit event is null.");

            var expectedException =
                new AuditEventProcessingValidationException(
                    message: "Audit event processing validation error occurred, fix the errors and try again.",
                    innerException: nullAuditEventProcessingException);

            // when
            ValueTask<AuditEvent> recordAuditEventTask =
                this.auditEventProcessingService.RecordAuditEventAsync(
                    nullAuditEvent, randomCancellationToken);

            AuditEventProcessingValidationException actualException =
                await Assert.ThrowsAsync<AuditEventProcessingValidationException>(
                    recordAuditEventTask.AsTask);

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
