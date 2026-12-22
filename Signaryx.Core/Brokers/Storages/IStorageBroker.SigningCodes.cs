// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial interface IStorageBroker
    {
        ValueTask<SigningCode> InsertSigningCodeAsync(
            SigningCode signingCode,
            CancellationToken cancellationToken = default);

        ValueTask<List<SigningCode>> SelectSigningCodesByParticipantIdAsync(
            Guid participantId,
            CancellationToken cancellationToken = default);

        ValueTask<SigningCode> SelectSigningCodeByIdAsync(
            Guid signingCodeId,
            CancellationToken cancellationToken = default);

        ValueTask<SigningCode> UpdateSigningCodeAsync(
            SigningCode signingCode,
            SigningCode storageSigningCode,
            CancellationToken cancellationToken = default);
    }
}
