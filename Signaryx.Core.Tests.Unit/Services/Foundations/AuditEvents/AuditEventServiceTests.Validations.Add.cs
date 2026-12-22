// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfTextIsTooLongAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            AuditEvent invalidAuditEvent = CreateRandomAuditEvent(GetRandomDateTimeOffset());
            invalidAuditEvent.ActorId = GetRandomStringWithLengthOf(256);
            invalidAuditEvent.Detail = GetRandomStringWithLengthOf(1001);
            invalidAuditEvent.IpAddress = GetRandomStringWithLengthOf(46);
            invalidAuditEvent.UserAgent = GetRandomStringWithLengthOf(513);

            var invalidAuditEventException =
                new InvalidAuditEventException(
                    message: "Audit event is invalid, fix the errors and try again.");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.ActorId),
                values: "Must be 255 characters or fewer");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.Detail),
                values: "Must be 1000 characters or fewer");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.IpAddress),
                values: "Must be 45 characters or fewer");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.UserAgent),
                values: "Must be 512 characters or fewer");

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

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfFirstEventHasPreviousHashAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            AuditEvent invalidAuditEvent = CreateRandomAuditEvent(GetRandomDateTimeOffset());
            invalidAuditEvent.SequenceNumber = 1;

            var invalidAuditEventException =
                new InvalidAuditEventException(
                    message: "Audit event is invalid, fix the errors and try again.");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.PreviousHash),
                values: "Must be empty for the first event");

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

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfLaterEventHasNoPreviousHashAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            AuditEvent invalidAuditEvent = CreateRandomAuditEvent(GetRandomDateTimeOffset());
            invalidAuditEvent.PreviousHash = null;

            var invalidAuditEventException =
                new InvalidAuditEventException(
                    message: "Audit event is invalid, fix the errors and try again.");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.PreviousHash),
                values: "Must be the hash of the event before it");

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

        [Theory]
        [InlineData(-61)]
        [InlineData(61)]
        public async Task ShouldThrowValidationExceptionOnAddIfCreatedDateIsNotRecentAndLogItAsync(int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            AuditEvent invalidAuditEvent = CreateRandomAuditEvent(invalidDate);

            var invalidAuditEventException =
                new InvalidAuditEventException(
                    message: "Audit event is invalid, fix the errors and try again.");

            invalidAuditEventException.AddData(
                key: nameof(AuditEvent.CreatedDate),
                values: "Date is not recent");

            var expectedAuditEventValidationException =
                new AuditEventValidationException(
                    message: "Audit event validation error occurred, fix the errors and try again.",
                    innerException: invalidAuditEventException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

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

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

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
