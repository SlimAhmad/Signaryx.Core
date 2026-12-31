// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Core.Services.Foundations.Codes
{
    internal interface ICodeService
    {
        ValueTask<string> GenerateCodeAsync(
            CancellationToken cancellationToken = default);

        ValueTask<string> HashCodeAsync(
            string code,
            CancellationToken cancellationToken = default);

        ValueTask<bool> VerifyCodeAsync(
            string code,
            string hash,
            CancellationToken cancellationToken = default);
    }
}
