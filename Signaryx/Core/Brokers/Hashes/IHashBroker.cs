// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Core.Brokers.Hashes
{
    internal interface IHashBroker
    {
        ValueTask<string> ComputeSha256HashAsync(
            Stream content,
            CancellationToken cancellationToken = default);
    }
}
