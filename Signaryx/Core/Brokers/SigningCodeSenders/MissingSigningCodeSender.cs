// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Abstractions.SigningCodes.Exceptions;

namespace Signaryx.Core.Brokers.SigningCodeSenders
{
    // Stands in when the application gave no sender, so everything except sending codes still works.
    internal class MissingSigningCodeSender : ISigningCodeSender
    {
        public ValueTask SendSigningCodeAsync(
            SigningCodeMessage signingCodeMessage,
            CancellationToken cancellationToken = default)
        {
            throw new SigningCodeSenderDependencyException(
                message: "No signing code sender is set up. Call UseSigningCodeSender," +
                    " or pass one to the SignaryxClient constructor.");
        }
    }
}
