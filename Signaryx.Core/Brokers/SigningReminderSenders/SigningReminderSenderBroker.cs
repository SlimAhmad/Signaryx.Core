// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningReminders;

namespace Signaryx.Core.Brokers.SigningReminderSenders
{
    internal class SigningReminderSenderBroker : ISigningReminderSenderBroker
    {
        private readonly ISigningReminderSender signingReminderSender;

        public SigningReminderSenderBroker(ISigningReminderSender signingReminderSender) =>
            this.signingReminderSender = signingReminderSender;

        public async ValueTask SendSigningReminderAsync(
            SigningReminder signingReminder,
            CancellationToken cancellationToken = default) =>
            await this.signingReminderSender.SendSigningReminderAsync(signingReminder, cancellationToken);
    }
}
