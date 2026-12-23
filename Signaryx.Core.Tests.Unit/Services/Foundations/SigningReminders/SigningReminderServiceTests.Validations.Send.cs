// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Core.Models.Services.Foundations.SigningReminders.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningReminders
{
    public partial class SigningReminderServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfMessageIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningReminder nullMessage = null;

            var nullSigningReminderException =
                new NullSigningReminderException(
                    message: "Signing reminder is null.");

            var expectedException =
                new SigningReminderValidationException(
                    message: "Signing reminder validation error occurred, fix the errors and try again.",
                    innerException: nullSigningReminderException);

            // when
            ValueTask<SigningReminder> sendSigningReminderTask =
                this.signingReminderService.SendSigningReminderAsync(
                    nullMessage, randomCancellationToken);

            SigningReminderValidationException actualException =
                await Assert.ThrowsAsync<SigningReminderValidationException>(
                    sendSigningReminderTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
