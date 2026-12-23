// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens;

namespace Signaryx.AspNetCore.Services.Foundations.SignerTokens
{
    public interface ISignerTokenService
    {
        /// <summary>
        /// Creates a token that lets one participant open, sign and decline one signing session until it expires.
        /// Send it only to that participant, because whoever has the token is treated as that participant.
        /// </summary>
        ValueTask<string> AddSignerTokenAsync(
            Signer signer,
            DateTimeOffset expirationDate,
            CancellationToken cancellationToken = default);

        /// <summary>Says which participant a token belongs to, and refuses changed and expired tokens.</summary>
        ValueTask<Signer> RetrieveSignerByTokenAsync(
            string signerToken,
            CancellationToken cancellationToken = default);
    }
}
