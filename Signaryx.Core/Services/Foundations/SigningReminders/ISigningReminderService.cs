// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningReminders;

namespace Signaryx.Core.Services.Foundations.SigningReminders
{
    internal interface ISigningReminderService
    {
        ValueTask<SigningReminder> SendSigningReminderAsync(
            SigningReminder signingReminder,
            CancellationToken cancellationToken = default);
    }
}
