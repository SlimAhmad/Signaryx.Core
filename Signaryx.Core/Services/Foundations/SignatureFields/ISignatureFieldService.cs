// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;

namespace Signaryx.Core.Services.Foundations.SignatureFields
{
    internal interface ISignatureFieldService
    {
        ValueTask<SignatureField> AddSignatureFieldAsync(
            SignatureField signatureField,
            CancellationToken cancellationToken = default);

        ValueTask<List<SignatureField>> RetrieveSignatureFieldsBySigningSessionIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<SignatureField> ModifySignatureFieldAsync(
            SignatureField signatureField,
            CancellationToken cancellationToken = default);
    }
}
