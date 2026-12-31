// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Blazor.Brokers.Identifiers
{
    internal interface IIdentifierBroker
    {
        ValueTask<Guid> GetIdentifierAsync(CancellationToken cancellationToken = default);
    }
}
