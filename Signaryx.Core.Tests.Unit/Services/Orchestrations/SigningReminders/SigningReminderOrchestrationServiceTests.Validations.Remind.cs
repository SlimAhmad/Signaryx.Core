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
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningReminders.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningReminders
{
    public partial class SigningReminderOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRemindIfIdsAreInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidTenantId = Guid.Empty;
            Guid invalidSigningSessionId = Guid.Empty;

            var invalidSigningReminderOrchestrationException =
                new InvalidSigningReminderOrchestrationException(
                    message: "Signing reminder is invalid, fix the errors and try again.");

            invalidSigningReminderOrchestrationException.AddData(
                key: nameof(SigningReminder.TenantId),
                values: "Required");

            invalidSigningReminderOrchestrationException.AddData(
                key: nameof(SigningReminder.SigningSessionId),
                values: "Required");

            var expectedException =
                new SigningReminderOrchestrationValidationException(
                    message: "Signing reminder orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningReminderOrchestrationException);

            // when
            ValueTask<List<Participant>> remindSignersTask =
                this.signingReminderOrchestrationService.RemindSignersAsync(
                    invalidTenantId, invalidSigningSessionId, randomCancellationToken);

            SigningReminderOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningReminderOrchestrationValidationException>(
                    remindSignersTask.AsTask);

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
