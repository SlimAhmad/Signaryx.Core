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

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnAddIfAuditEventIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidAuditEvent = new AuditEvent
            {
                ActorId = invalidText,
                DocumentHash = invalidText,
                Hash = invalidText
            };

            var invalidAuditEventException =
                new InvalidAuditEventException(
                    message: "Audit event is invalid, fix the errors and try again.");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.Id),
                values: "Required");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.TenantId),
                values: "Required");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.SigningSessionId),
                values: "Required");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.SequenceNumber),
                values: "Must be 1 or higher");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.ActorId),
                values: "Required");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.DocumentHash),
                values: "Must be a lowercase SHA-256 hash");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.Hash),
                values: "Must be a lowercase SHA-256 hash");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.CreatedDate),
                values: "Required");

            var expectedAuditEventValidationException =
                new AuditEventValidationException(
                    message: "Audit event validation error occurred, fix the errors and try again.",
                    innerException: invalidAuditEventException);

            // when
            ValueTask<AuditEvent> addAuditEventTask =
                this.auditEventService.AddAuditEventAsync(
                    invalidAuditEvent, randomCancellationToken);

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
