// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;

namespace Signaryx.Core.Services.Processings.SignatureIdentities
{
    internal interface ISignatureIdentityProcessingService
    {
        ValueTask<SignatureIdentity> RevokeSignatureIdentityAsync(
            Guid tenantId,
            Guid signatureIdentityId,
            CancellationToken cancellationToken = default);

        ValueTask<SignatureIdentity> AddSignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default);
    }
}
