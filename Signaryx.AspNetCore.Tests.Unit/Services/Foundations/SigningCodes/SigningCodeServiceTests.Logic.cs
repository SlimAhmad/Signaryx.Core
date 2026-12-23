// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        [Fact]
        public async Task ShouldAddSigningCodeAsync()
        {
            // given
            SigningAction signingAction = new SigningAction();
            DateTimeOffset expectedResult = DateTimeOffset.UtcNow;

            this.signaryxBrokerMock.Setup(broker =>
                broker.SendSigningCodeAsync(signingAction, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            DateTimeOffset actualResult =
                await this.signingCodeService.AddSigningCodeAsync(signingAction, TestToken);

            // then
            actualResult.Should().Be(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.SendSigningCodeAsync(signingAction, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldConfirmSigningCodeAsync()
        {
            // given
            SigningAction signingAction = new SigningAction();
            string code = Guid.NewGuid().ToString();
            Participant expectedResult = new Participant();

            this.signaryxBrokerMock.Setup(broker =>
                broker.ConfirmSigningCodeAsync(signingAction, code, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            Participant actualResult =
                await this.signingCodeService.ConfirmSigningCodeAsync(signingAction, code, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.ConfirmSigningCodeAsync(signingAction, code, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
