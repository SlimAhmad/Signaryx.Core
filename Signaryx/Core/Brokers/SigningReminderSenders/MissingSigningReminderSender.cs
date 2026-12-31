// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Abstractions.SigningReminders.Exceptions;

namespace Signaryx.Core.Brokers.SigningReminderSenders
{
    // Stands in when the application gave no sender, so everything except sending reminders still works.
    internal class MissingSigningReminderSender : ISigningReminderSender
    {
        public ValueTask SendSigningReminderAsync(
            SigningReminder signingReminder,
            CancellationToken cancellationToken = default)
        {
            throw new SigningReminderSenderDependencyException(
                message: "No signing reminder sender is set up. Call UseSigningReminderSender," +
                    " or pass one to the SignaryxClient constructor.");
        }
    }
}
