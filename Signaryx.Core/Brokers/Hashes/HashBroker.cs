// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Core.Brokers.Hashes
{
    internal class HashBroker : IHashBroker
    {
        public async ValueTask<string> ComputeSha256HashAsync(
            Stream content,
            CancellationToken cancellationToken = default)
        {
            byte[] hash = await SHA256.HashDataAsync(content, cancellationToken);

            return Convert.ToHexStringLower(hash);
        }
    }
}
