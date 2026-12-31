// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;

namespace Signaryx.Core.Services.Foundations.SignatureIdentities
{
    internal interface ISignatureIdentityService
    {
        ValueTask<SignatureIdentity> AddSignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default);

        ValueTask<SignatureIdentity> RetrieveSignatureIdentityByIdAsync(
            Guid signatureIdentityId,
            CancellationToken cancellationToken = default);

        ValueTask<SignatureIdentity> ModifySignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default);
    }
}
