// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        public DbSet<SignatureIdentity> SignatureIdentities { get; set; }

        public async ValueTask<SignatureIdentity> InsertSignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default) =>
            await InsertAsync(signatureIdentity, cancellationToken);

        public async ValueTask<SignatureIdentity> SelectSignatureIdentityByIdAsync(
            Guid signatureIdentityId,
            CancellationToken cancellationToken = default) =>
            await SelectAsync<SignatureIdentity>(
                signatureIdentity => signatureIdentity.Id == signatureIdentityId, cancellationToken);

        public async ValueTask<SignatureIdentity> UpdateSignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default) =>
            await UpdateAsync(signatureIdentity, cancellationToken);
    }
}
