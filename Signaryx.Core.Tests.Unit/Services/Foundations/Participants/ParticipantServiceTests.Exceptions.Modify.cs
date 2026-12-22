// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Participants
{
    public partial class ParticipantServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnModifyIfConcurrencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            Participant storageParticipant = CreateStorageParticipant(someParticipant);
            var dbUpdateConcurrencyException = new DbUpdateConcurrencyException();
            dbUpdateConcurrencyException.Data.Add("ErrorCode", new List<string> { "DbUpdateConcurrencyException" });

            var lockedParticipantException =
                new LockedParticipantException(
                    message: "Participant was changed by another request, try again.",
                    innerException: dbUpdateConcurrencyException,
                    data: dbUpdateConcurrencyException.Data);

            var expectedParticipantDependencyValidationException =
                new ParticipantDependencyValidationException(
                    message: "Participant dependency validation error occurred, fix the errors and try again.",
                    innerException: lockedParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateParticipantAsync(someParticipant, storageParticipant, randomCancellationToken))
                    .ThrowsAsync(dbUpdateConcurrencyException);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    someParticipant, randomCancellationToken);

            ParticipantDependencyValidationException actualParticipantDependencyValidationException =
                await Assert.ThrowsAsync<ParticipantDependencyValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantDependencyValidationException.Should()
                .BeEquivalentTo(expectedParticipantDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(someParticipant, storageParticipant, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantDependencyValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
