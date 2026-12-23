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

namespace Signaryx.Core.Tests.Unit.Clients.SigningReminders
{
    public partial class SigningRemindersClientTests
    {
        [Fact]
        public async Task ShouldRemindSignersAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            Guid inputSigningSessionId = Guid.NewGuid();
            var expectedParticipants = new List<Participant>();

            this.signingReminderOrchestrationServiceMock.Setup(service =>
                service.RemindSignersAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                        .ReturnsAsync(expectedParticipants);

            // when
            List<Participant> actualParticipants =
                await this.signingRemindersClient.RemindSignersAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualParticipants.Should().BeSameAs(expectedParticipants);

            this.signingReminderOrchestrationServiceMock.Verify(service =>
                service.RemindSignersAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                        Times.Once);

            this.signingReminderOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
