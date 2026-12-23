// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;

namespace Signaryx.Core.Clients.SignatureIdentities
{
    public interface ISignatureIdentitiesClient
    {
        /// <summary>Saves a person's signature.</summary>
        ValueTask<SignatureIdentity> AddSignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default);

        /// <summary>Revokes a saved signature for good. Earlier approvals keep it.</summary>
        ValueTask<SignatureIdentity> RevokeSignatureIdentityAsync(
            Guid tenantId,
            Guid signatureIdentityId,
            CancellationToken cancellationToken = default);
    }
}
