// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Core.Services.Foundations.Hashes
{
    internal interface IHashService
    {
        ValueTask<string> GenerateHashAsync(
            Stream content,
            CancellationToken cancellationToken = default);
    }
}
