// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Abstractions.SigningReminders
{
    /// <summary>
    /// Reminds signers that it is their turn. The app implements it with its own email or text message service.
    /// </summary>
    public interface ISigningReminderSender
    {
        /// <exception cref="Exceptions.SigningReminderSenderValidationException">
        /// The message can't be sent to this person: for example the address doesn't exist.
        /// </exception>
        /// <exception cref="Exceptions.SigningReminderSenderDependencyException">
        /// The email or text message service failed.
        /// </exception>
        ValueTask SendSigningReminderAsync(
            SigningReminder signingReminder,
            CancellationToken cancellationToken = default);
    }
}
