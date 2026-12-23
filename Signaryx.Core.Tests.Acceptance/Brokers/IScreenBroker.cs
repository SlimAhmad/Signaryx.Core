// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Core.Tests.Acceptance.Brokers
{
    // A signing screen as a person uses it.
    public interface IScreenBroker
    {
        ValueTask OpenAsync(Uri apiAddress, string signerToken, CancellationToken cancellationToken);
        ValueTask ClickAsync(string name, CancellationToken cancellationToken);
        ValueTask TypeAsync(string name, string text, CancellationToken cancellationToken);
        ValueTask WaitForStateAsync(string expectedState);
        ValueTask CloseAsync(CancellationToken cancellationToken);
    }
}
