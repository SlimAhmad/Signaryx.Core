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
using Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.AuditEvents
{
    public partial class AuditEventProcessingServiceTests
    {
        [Fact]
        public async Task ShouldRecordFirstAuditEventAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Guid inputSigningSessionId = Guid.NewGuid();
            AuditEvent inputAuditEvent = CreateRandomAuditEvent(inputSigningSessionId);
            AuditEvent previousAuditEvent = null;
            List<AuditEvent> retrievedAuditEvents = [];

            AuditEvent linkedAuditEvent =
                CreateLinkedAuditEvent(inputAuditEvent, previousAuditEvent, randomDateTimeOffset);

            AuditEvent addedAuditEvent = linkedAuditEvent.DeepClone();
            AuditEvent expectedAuditEvent = addedAuditEvent.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedAuditEvents);

            this.auditEventServiceMock.Setup(service =>
                service.AddAuditEventAsync(
                    It.Is(SameAuditEventAs(linkedAuditEvent)), randomCancellationToken))
                    .ReturnsAsync(addedAuditEvent);

            // when
            AuditEvent actualAuditEvent =
                await this.auditEventProcessingService.RecordAuditEventAsync(
                    inputAuditEvent, randomCancellationToken);

            // then
            actualAuditEvent.Should().BeEquivalentTo(expectedAuditEvent);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.auditEventServiceMock.Verify(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.auditEventServiceMock.Verify(service =>
                service.AddAuditEventAsync(
                    It.Is(SameAuditEventAs(linkedAuditEvent)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldLinkAuditEventToTheLastOneOnRecordAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Guid inputSigningSessionId = Guid.NewGuid();
            AuditEvent inputAuditEvent = CreateRandomAuditEvent(inputSigningSessionId);

            AuditEvent firstAuditEvent =
                CreateRandomAuditEvent(inputSigningSessionId, AuditEventType.SessionCreated);

            AuditEvent previousAuditEvent =
                CreateRandomAuditEvent(inputSigningSessionId, AuditEventType.SessionStarted);

            firstAuditEvent.SequenceNumber = 1;
            previousAuditEvent.SequenceNumber = 2;
            List<AuditEvent> retrievedAuditEvents = [previousAuditEvent, firstAuditEvent];

            AuditEvent linkedAuditEvent =
                CreateLinkedAuditEvent(inputAuditEvent, previousAuditEvent, randomDateTimeOffset);

            AuditEvent addedAuditEvent = linkedAuditEvent.DeepClone();
            AuditEvent expectedAuditEvent = addedAuditEvent.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedAuditEvents);

            this.auditEventServiceMock.Setup(service =>
                service.AddAuditEventAsync(
                    It.Is(SameAuditEventAs(linkedAuditEvent)), randomCancellationToken))
                    .ReturnsAsync(addedAuditEvent);

            // when
            AuditEvent actualAuditEvent =
                await this.auditEventProcessingService.RecordAuditEventAsync(
                    inputAuditEvent, randomCancellationToken);

            // then
            actualAuditEvent.Should().BeEquivalentTo(expectedAuditEvent);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.auditEventServiceMock.Verify(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.auditEventServiceMock.Verify(service =>
                service.AddAuditEventAsync(
                    It.Is(SameAuditEventAs(linkedAuditEvent)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnAuditEventOnRecordIfAlreadyRecordedAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();
            AuditEvent inputAuditEvent = CreateRandomAuditEvent(inputSigningSessionId);
            AuditEvent recordedAuditEvent = CreateRandomAuditEvent(inputSigningSessionId);
            recordedAuditEvent.ParticipantId = inputAuditEvent.ParticipantId;

            List<AuditEvent> retrievedAuditEvents =
                [CreateRandomAuditEvent(inputSigningSessionId), recordedAuditEvent];

            AuditEvent expectedAuditEvent = recordedAuditEvent.DeepClone();

            this.auditEventServiceMock.Setup(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedAuditEvents);

            // when
            AuditEvent actualAuditEvent =
                await this.auditEventProcessingService.RecordAuditEventAsync(
                    inputAuditEvent, randomCancellationToken);

            // then
            actualAuditEvent.Should().BeEquivalentTo(expectedAuditEvent);

            this.auditEventServiceMock.Verify(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRecordAuditEventAfterAnotherOneIfTheyCollideAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Guid inputSigningSessionId = Guid.NewGuid();
            AuditEvent inputAuditEvent = CreateRandomAuditEvent(inputSigningSessionId);

            AuditEvent otherAuditEvent =
                CreateRandomAuditEvent(inputSigningSessionId, AuditEventType.SessionCreated);

            otherAuditEvent.SequenceNumber = 1;

            AuditEvent collidingAuditEvent =
                CreateLinkedAuditEvent(inputAuditEvent, previousAuditEvent: null, randomDateTimeOffset);

            AuditEvent linkedAuditEvent =
                CreateLinkedAuditEvent(inputAuditEvent, otherAuditEvent, randomDateTimeOffset);

            AuditEvent expectedAuditEvent = linkedAuditEvent.DeepClone();

            var alreadyExistsAuditEventException =
                new AlreadyExistsAuditEventException(
                    message: GetRandomString(),
                    innerException: new Exception(),
                    data: new Dictionary<string, object>());

            var auditEventDependencyValidationException =
                new AuditEventDependencyValidationException(
                    message: GetRandomString(),
                    innerException: alreadyExistsAuditEventException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.auditEventServiceMock.SetupSequence(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(new List<AuditEvent>())
                    .ReturnsAsync([otherAuditEvent]);

            this.auditEventServiceMock.Setup(service =>
                service.AddAuditEventAsync(
                    It.Is(SameAuditEventAs(collidingAuditEvent)), randomCancellationToken))
                    .ThrowsAsync(auditEventDependencyValidationException);

            this.auditEventServiceMock.Setup(service =>
                service.AddAuditEventAsync(
                    It.Is(SameAuditEventAs(linkedAuditEvent)), randomCancellationToken))
                    .ReturnsAsync(linkedAuditEvent);

            // when
            AuditEvent actualAuditEvent =
                await this.auditEventProcessingService.RecordAuditEventAsync(
                    inputAuditEvent, randomCancellationToken);

            // then
            actualAuditEvent.Should().BeEquivalentTo(expectedAuditEvent);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Exactly(2));

            this.auditEventServiceMock.Verify(service =>
                service.RetrieveAuditEventsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Exactly(2));

            this.auditEventServiceMock.Verify(service =>
                service.AddAuditEventAsync(
                    It.Is(SameAuditEventAs(collidingAuditEvent)), randomCancellationToken),
                    Times.Once);

            this.auditEventServiceMock.Verify(service =>
                service.AddAuditEventAsync(
                    It.Is(SameAuditEventAs(linkedAuditEvent)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
