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

namespace Signaryx.Core.Tests.Unit.Clients.SigningCodes
{
    public partial class SigningCodesClientTests
    {
        [Fact]
        public async Task ShouldSendSigningCodeAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputSigningAction = new SigningAction();
            var expectedExpirationDate = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);

            this.signingCodeCoordinationServiceMock.Setup(service =>
                service.SendSigningCodeAsync(
                    inputSigningAction, randomCancellationToken))
                        .ReturnsAsync(expectedExpirationDate);

            // when
            DateTimeOffset actualExpirationDate =
                await this.signingCodesClient.SendSigningCodeAsync(
                    inputSigningAction, randomCancellationToken);

            // then
            actualExpirationDate.Should().Be(expectedExpirationDate);

            this.signingCodeCoordinationServiceMock.Verify(service =>
                service.SendSigningCodeAsync(
                    inputSigningAction, randomCancellationToken),
                        Times.Once);

            this.signingCodeCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldConfirmSigningCodeAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputSigningAction = new SigningAction();
            string inputCode = GetRandomString();
            var expectedParticipant = new Participant();

            this.signingCodeCoordinationServiceMock.Setup(service =>
                service.ConfirmSigningCodeAsync(
                    inputSigningAction, inputCode, randomCancellationToken))
                        .ReturnsAsync(expectedParticipant);

            // when
            Participant actualParticipant =
                await this.signingCodesClient.ConfirmSigningCodeAsync(
                    inputSigningAction, inputCode, randomCancellationToken);

            // then
            actualParticipant.Should().BeSameAs(expectedParticipant);

            this.signingCodeCoordinationServiceMock.Verify(service =>
                service.ConfirmSigningCodeAsync(
                    inputSigningAction, inputCode, randomCancellationToken),
                        Times.Once);

            this.signingCodeCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
