// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Abstractions.SigningCodes
{
    /// <summary>
    /// Sends one-time codes to signers. The app implements it with its own email or text message service.
    /// </summary>
    public interface ISigningCodeSender
    {
        /// <exception cref="Exceptions.SigningCodeSenderValidationException">
        /// The message can't be sent to this person: for example the address doesn't exist.
        /// </exception>
        /// <exception cref="Exceptions.SigningCodeSenderDependencyException">
        /// The email or text message service failed.
        /// </exception>
        ValueTask SendSigningCodeAsync(
            SigningCodeMessage signingCodeMessage,
            CancellationToken cancellationToken = default);
    }
}
