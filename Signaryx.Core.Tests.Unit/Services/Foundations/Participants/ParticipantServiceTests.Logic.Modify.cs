// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Participants
{
    public partial class ParticipantServiceTests
    {
        [Fact]
        public async Task ShouldModifyParticipantAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant randomParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            Participant inputParticipant = randomParticipant;
            Participant storageParticipant = CreateStorageParticipant(inputParticipant);
            Participant updatedParticipant = inputParticipant.DeepClone();
            Participant expectedParticipant = updatedParticipant.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(inputParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateParticipantAsync(inputParticipant, storageParticipant, randomCancellationToken))
                    .ReturnsAsync(updatedParticipant);

            // when
            Participant actualParticipant =
                await this.participantService.ModifyParticipantAsync(
                    inputParticipant, randomCancellationToken);

            // then
            actualParticipant.Should().BeEquivalentTo(expectedParticipant);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(inputParticipant, storageParticipant, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldConfirmParticipantOnModifyAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant randomParticipant = CreateRandomConfirmedParticipant(randomDateTimeOffset);
            Participant inputParticipant = randomParticipant;
            Participant storageParticipant = inputParticipant.DeepClone();
            storageParticipant.ConfirmedDate = null;
            Participant updatedParticipant = inputParticipant.DeepClone();
            Participant expectedParticipant = updatedParticipant.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(inputParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateParticipantAsync(inputParticipant, storageParticipant, randomCancellationToken))
                    .ReturnsAsync(updatedParticipant);

            // when
            Participant actualParticipant =
                await this.participantService.ModifyParticipantAsync(
                    inputParticipant, randomCancellationToken);

            // then
            actualParticipant.Should().BeEquivalentTo(expectedParticipant);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(inputParticipant, storageParticipant, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRemindParticipantOnModifyAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant randomParticipant = CreateRandomRemindedParticipant(randomDateTimeOffset);
            Participant inputParticipant = randomParticipant;
            Participant storageParticipant = inputParticipant.DeepClone();
            storageParticipant.RemindedDate = null;
            Participant updatedParticipant = inputParticipant.DeepClone();
            Participant expectedParticipant = updatedParticipant.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(inputParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateParticipantAsync(inputParticipant, storageParticipant, randomCancellationToken))
                    .ReturnsAsync(updatedParticipant);

            // when
            Participant actualParticipant =
                await this.participantService.ModifyParticipantAsync(
                    inputParticipant, randomCancellationToken);

            // then
            actualParticipant.Should().BeEquivalentTo(expectedParticipant);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(inputParticipant, storageParticipant, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
