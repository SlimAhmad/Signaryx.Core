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

namespace Signaryx.Core.Tests.Unit.Services.Foundations.AuditEvents
{
    public partial class AuditEventServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfAuditEventIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            AuditEvent nullAuditEvent = null;

            var nullAuditEventException =
                new NullAuditEventException(
                    message: "Audit event is null.");

            var expectedAuditEventValidationException =
                new AuditEventValidationException(
                    message: "Audit event validation error occurred, fix the errors and try again.",
                    innerException: nullAuditEventException);

            // when
            ValueTask<AuditEvent> addAuditEventTask =
                this.auditEventService.AddAuditEventAsync(
                    nullAuditEvent, randomCancellationToken);

            AuditEventValidationException actualAuditEventValidationException =
                await Assert.ThrowsAsync<AuditEventValidationException>(
                    addAuditEventTask.AsTask);

            // then
            actualAuditEventValidationException.Should()
                .BeEquivalentTo(expectedAuditEventValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertAuditEventAsync(
                    It.IsAny<AuditEvent>(), It.IsAny<CancellationToken>()),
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
