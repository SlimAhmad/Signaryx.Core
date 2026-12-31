// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.SigningReminderSenders;

namespace Signaryx.Core.Services.Foundations.SigningReminders
{
    internal partial class SigningReminderService : ISigningReminderService
    {
        private readonly ISigningReminderSenderBroker signingReminderSenderBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningReminderService(
            ISigningReminderSenderBroker signingReminderSenderBroker,
            ILoggingBroker loggingBroker)
        {
            this.signingReminderSenderBroker = signingReminderSenderBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningReminder> SendSigningReminderAsync(
            SigningReminder signingReminder,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningReminder(signingReminder);

            await this.signingReminderSenderBroker.SendSigningReminderAsync(
                signingReminder, cancellationToken);

            return signingReminder;
        }, cancellationToken);
    }
}
