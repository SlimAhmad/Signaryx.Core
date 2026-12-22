// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        public DbSet<SignatureField> SignatureFields { get; set; }

        public async ValueTask<SignatureField> InsertSignatureFieldAsync(
            SignatureField signatureField,
            CancellationToken cancellationToken = default) =>
            await InsertAsync(signatureField, cancellationToken);

        public async ValueTask<List<SignatureField>> SelectSignatureFieldsBySigningSessionIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await SelectAllAsync<SignatureField>(
                signatureField => signatureField.SigningSessionId == signingSessionId, cancellationToken);

        public async ValueTask<SignatureField> SelectSignatureFieldByIdAsync(
            Guid signatureFieldId,
            CancellationToken cancellationToken = default) =>
            await SelectAsync<SignatureField>(
                signatureField => signatureField.Id == signatureFieldId, cancellationToken);

        public async ValueTask<SignatureField> UpdateSignatureFieldAsync(
            SignatureField signatureField,
            SignatureField storageSignatureField,
            CancellationToken cancellationToken = default) =>
            await UpdateAsync(signatureField, storageSignatureField, cancellationToken);
    }
}
