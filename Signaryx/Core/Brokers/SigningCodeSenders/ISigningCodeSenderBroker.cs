// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningCodes;

namespace Signaryx.Core.Brokers.SigningCodeSenders
{
    internal interface ISigningCodeSenderBroker
    {
        ValueTask SendSigningCodeAsync(
            SigningCodeMessage signingCodeMessage,
            CancellationToken cancellationToken = default);
    }
}
