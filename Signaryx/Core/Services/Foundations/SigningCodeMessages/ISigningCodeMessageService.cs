// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningCodes;

namespace Signaryx.Core.Services.Foundations.SigningCodeMessages
{
    internal interface ISigningCodeMessageService
    {
        ValueTask<SigningCodeMessage> SendSigningCodeMessageAsync(
            SigningCodeMessage signingCodeMessage,
            CancellationToken cancellationToken = default);
    }
}
