// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.AspNetCore.Brokers.Protections
{
    public interface IProtectionBroker
    {
        ValueTask<string> ProtectAsync(
            string text,
            DateTimeOffset expirationDate,
            CancellationToken cancellationToken = default);

        ValueTask<string> UnprotectAsync(
            string protectedText,
            CancellationToken cancellationToken = default);
    }
}
