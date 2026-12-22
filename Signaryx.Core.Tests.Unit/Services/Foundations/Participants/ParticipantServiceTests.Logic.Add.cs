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
        public async Task ShouldAddParticipantAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant randomParticipant = CreateRandomParticipant(randomDateTimeOffset);
            Participant inputParticipant = randomParticipant;
            Participant insertedParticipant = inputParticipant.DeepClone();
            Participant expectedParticipant = insertedParticipant.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertParticipantAsync(inputParticipant, randomCancellationToken))
                    .ReturnsAsync(insertedParticipant);

            // when
            Participant actualParticipant =
                await this.participantService.AddParticipantAsync(
                    inputParticipant, randomCancellationToken);

            // then
            actualParticipant.Should().BeEquivalentTo(expectedParticipant);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(inputParticipant, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
