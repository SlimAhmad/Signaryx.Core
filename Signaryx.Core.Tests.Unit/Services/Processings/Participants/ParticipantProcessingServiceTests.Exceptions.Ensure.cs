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
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Processings.Participants.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.Participants
{
    public partial class ParticipantProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnEnsureIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();

            List<Participant> someParticipants =
                [CreateRandomParticipant(someSigningSessionId)];

            var expectedException =
                new ParticipantProcessingDependencyValidationException(
                    message: "Participant processing dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<Participant>> ensureParticipantsTask =
                this.participantProcessingService.EnsureParticipantsAsync(
                    someSigningSessionId, someParticipants, randomCancellationToken);

            ParticipantProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingDependencyValidationException>(
                    ensureParticipantsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
