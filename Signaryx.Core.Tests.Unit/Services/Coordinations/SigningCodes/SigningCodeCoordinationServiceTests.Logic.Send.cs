// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningCodes
{
    public partial class SigningCodeCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldSendSigningCodeAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningAction inputAction = CreateRandomSigningAction();
            Participant signer = CreateRandomParticipant();
            DateTimeOffset expirationDate = GetRandomDateTimeOffset();
            DateTimeOffset expectedExpirationDate = expirationDate;

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignerAsync(inputAction, randomCancellationToken))
                    .ReturnsAsync(signer);

            this.signingCodeOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SendSigningCodeAsync(signer, randomCancellationToken))
                    .ReturnsAsync(expirationDate);

            // when
            DateTimeOffset actualExpirationDate =
                await this.signingCodeCoordinationService.SendSigningCodeAsync(
                    inputAction, randomCancellationToken);

            // then
            actualExpirationDate.Should().Be(expectedExpirationDate);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignerAsync(inputAction, randomCancellationToken),
                    Times.Once);

            this.signingCodeOrchestrationServiceMock.Verify(service =>
                service.SendSigningCodeAsync(signer, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
