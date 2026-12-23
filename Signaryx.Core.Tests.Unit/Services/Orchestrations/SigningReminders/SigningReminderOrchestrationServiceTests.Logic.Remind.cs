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
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningReminders
{
    public partial class SigningReminderOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRemindSignersAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset lastDate = randomDateTimeOffset.AddHours(-23);
            SigningSession retrievedSigningSession = CreateSigningSession(startedDate: lastDate);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Participant earlierParticipant = CreateParticipant(signingOrder: 1, completedDate: lastDate);
            Participant firstSigner = CreateParticipant(signingOrder: 2);
            Participant secondSigner = CreateParticipant(signingOrder: 2);
            secondSigner.RemindedDate = lastDate;
            Participant laterParticipant = CreateParticipant(signingOrder: 3);

            List<Participant> retrievedParticipants =
                [laterParticipant, firstSigner, secondSigner, earlierParticipant];

            Participant firstReminded = CreateRemindedParticipant(firstSigner, randomDateTimeOffset);
            Participant secondReminded = CreateRemindedParticipant(secondSigner, randomDateTimeOffset);
            SigningReminder firstReminder = CreateSigningReminder(retrievedSigningSession, firstSigner);
            SigningReminder secondReminder = CreateSigningReminder(retrievedSigningSession, secondSigner);
            List<Participant> expectedParticipants = [firstReminded.DeepClone(), secondReminded.DeepClone()];

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            var sequence = new MockSequence();

            this.signingSessionServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.participantServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(
                    inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            this.participantServiceMock.InSequence(sequence).Setup(service =>
                service.ModifyParticipantAsync(
                    It.Is(SameParticipantAs(firstReminded)), randomCancellationToken))
                    .ReturnsAsync(firstReminded);

            this.signingReminderServiceMock.InSequence(sequence).Setup(service =>
                service.SendSigningReminderAsync(
                    It.Is(SameReminderAs(firstReminder)), randomCancellationToken))
                    .ReturnsAsync(firstReminder);

            this.participantServiceMock.InSequence(sequence).Setup(service =>
                service.ModifyParticipantAsync(
                    It.Is(SameParticipantAs(secondReminded)), randomCancellationToken))
                    .ReturnsAsync(secondReminded);

            this.signingReminderServiceMock.InSequence(sequence).Setup(service =>
                service.SendSigningReminderAsync(
                    It.Is(SameReminderAs(secondReminder)), randomCancellationToken))
                    .ReturnsAsync(secondReminder);

            // when
            List<Participant> actualParticipants =
                await this.signingReminderOrchestrationService.RemindSignersAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualParticipants.Should().BeEquivalentTo(expectedParticipants);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(
                    inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.AtLeastOnce);

            this.participantServiceMock.Verify(service =>
                service.ModifyParticipantAsync(
                    It.Is(SameParticipantAs(firstReminded)), randomCancellationToken),
                    Times.Once);

            this.signingReminderServiceMock.Verify(service =>
                service.SendSigningReminderAsync(
                    It.Is(SameReminderAs(firstReminder)), randomCancellationToken),
                    Times.Once);

            this.participantServiceMock.Verify(service =>
                service.ModifyParticipantAsync(
                    It.Is(SameParticipantAs(secondReminded)), randomCancellationToken),
                    Times.Once);

            this.signingReminderServiceMock.Verify(service =>
                service.SendSigningReminderAsync(
                    It.Is(SameReminderAs(secondReminder)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(22, 30, 30)]
        [InlineData(30, 22, 30)]
        [InlineData(30, 30, 22)]
        public async Task ShouldNotRemindSignersIfNobodyWaitedLongEnoughAsync(
            int hoursSinceStart,
            int hoursSinceEarlierSignature,
            int hoursSinceReminder)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SigningSession retrievedSigningSession =
                CreateSigningSession(startedDate: randomDateTimeOffset.AddHours(-hoursSinceStart));

            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;

            Participant earlierParticipant =
                CreateParticipant(
                    signingOrder: 1,
                    completedDate: randomDateTimeOffset.AddHours(-hoursSinceEarlierSignature));

            Participant signer = CreateParticipant(signingOrder: 2);
            signer.RemindedDate = randomDateTimeOffset.AddHours(-hoursSinceReminder);
            List<Participant> retrievedParticipants = [earlierParticipant, signer];

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            var sequence = new MockSequence();

            this.signingSessionServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.participantServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(
                    inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            List<Participant> actualParticipants =
                await this.signingReminderOrchestrationService.RemindSignersAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualParticipants.Should().BeEmpty();

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(
                    inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
