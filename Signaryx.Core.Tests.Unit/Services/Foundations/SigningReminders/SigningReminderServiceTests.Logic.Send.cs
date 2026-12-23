// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Abstractions.SigningReminders;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningReminders
{
    public partial class SigningReminderServiceTests
    {
        [Fact]
        public async Task ShouldSendSigningReminderAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningReminder inputMessage = CreateRandomSigningReminder();
            SigningReminder expectedMessage = inputMessage.DeepClone();

            // when
            SigningReminder actualMessage =
                await this.signingReminderService.SendSigningReminderAsync(
                    inputMessage, randomCancellationToken);

            // then
            actualMessage.Should().BeEquivalentTo(expectedMessage);

            this.signingReminderSenderBrokerMock.Verify(broker =>
                broker.SendSigningReminderAsync(inputMessage, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
