// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningReminders;

namespace Signaryx.Core.Tests.Acceptance.Brokers
{
    // Keeps each reminder instead of sending it, so that a test can see who was reminded.
    public class SigningReminderSender : ISigningReminderSender
    {
        private readonly ConcurrentQueue<SigningReminder> signingReminders = new();

        public ValueTask SendSigningReminderAsync(
            SigningReminder signingReminder,
            CancellationToken cancellationToken = default)
        {
            this.signingReminders.Enqueue(signingReminder);

            return ValueTask.CompletedTask;
        }

        public List<SigningReminder> GetSigningReminders(Guid signingSessionId)
        {
            return this.signingReminders.Where(signingReminder =>
                signingReminder.SigningSessionId == signingSessionId)
                    .ToList();
        }
    }
}
