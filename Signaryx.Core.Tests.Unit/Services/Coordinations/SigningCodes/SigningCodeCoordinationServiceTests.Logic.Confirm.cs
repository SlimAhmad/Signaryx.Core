// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningCodes
{
    public partial class SigningCodeCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldConfirmSigningCodeAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningAction inputAction = CreateRandomSigningAction();
            string inputCode = GetRandomString();
            Participant signer = CreateRandomParticipant();
            var usedSigningCode = new SigningCode();
            Participant confirmedSigner = signer.DeepClone();
            confirmedSigner.ConfirmedDate = GetRandomDateTimeOffset();
            Participant expectedParticipant = confirmedSigner.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignerAsync(inputAction, randomCancellationToken))
                    .ReturnsAsync(signer);

            this.signingCodeOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.ConfirmSigningCodeAsync(signer.Id, inputCode, randomCancellationToken))
                    .ReturnsAsync(usedSigningCode);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.ConfirmSignerAsync(inputAction, randomCancellationToken))
                    .ReturnsAsync(confirmedSigner);

            // when
            Participant actualParticipant =
                await this.signingCodeCoordinationService.ConfirmSigningCodeAsync(
                    inputAction, inputCode, randomCancellationToken);

            // then
            actualParticipant.Should().BeEquivalentTo(expectedParticipant);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignerAsync(inputAction, randomCancellationToken),
                    Times.Once);

            this.signingCodeOrchestrationServiceMock.Verify(service =>
                service.ConfirmSigningCodeAsync(signer.Id, inputCode, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.ConfirmSignerAsync(inputAction, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
