// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Blazor.Brokers.Identifiers
{
    internal class IdentifierBroker : IIdentifierBroker
    {
        public async ValueTask<Guid> GetIdentifierAsync(CancellationToken cancellationToken = default) =>
            Guid.NewGuid();
    }
}
