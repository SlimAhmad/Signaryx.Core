// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial interface IStorageBroker
    {
        ValueTask<SignatureField> InsertSignatureFieldAsync(
            SignatureField signatureField,
            CancellationToken cancellationToken = default);

        ValueTask<List<SignatureField>> SelectSignatureFieldsBySigningSessionIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<SignatureField> SelectSignatureFieldByIdAsync(
            Guid signatureFieldId,
            CancellationToken cancellationToken = default);

        ValueTask<SignatureField> UpdateSignatureFieldAsync(
            SignatureField signatureField,
            SignatureField storageSignatureField,
            CancellationToken cancellationToken = default);
    }
}
