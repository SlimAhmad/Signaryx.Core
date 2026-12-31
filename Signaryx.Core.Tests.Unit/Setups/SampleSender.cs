// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Abstractions.SigningReminders;

namespace Signaryx.Core.Tests.Unit.Setups
{
    public class SampleSender : ISigningCodeSender, ISigningReminderSender
    {
        public ValueTask SendSigningCodeAsync(
            SigningCodeMessage signingCodeMessage,
            CancellationToken cancellationToken = default) =>
            ValueTask.CompletedTask;

        public ValueTask SendSigningReminderAsync(
            SigningReminder signingReminder,
            CancellationToken cancellationToken = default) =>
            ValueTask.CompletedTask;
    }
}
