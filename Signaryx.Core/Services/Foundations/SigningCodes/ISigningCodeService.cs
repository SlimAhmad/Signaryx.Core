// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;

namespace Signaryx.Core.Services.Foundations.SigningCodes
{
    internal interface ISigningCodeService
    {
        ValueTask<SigningCode> AddSigningCodeAsync(
            SigningCode signingCode,
            CancellationToken cancellationToken = default);
    }
}
