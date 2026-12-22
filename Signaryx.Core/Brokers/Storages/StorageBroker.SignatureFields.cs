// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
    }
}
