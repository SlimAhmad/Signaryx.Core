// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        public DbSet<SigningCode> SigningCodes { get; set; }

        public async ValueTask<SigningCode> InsertSigningCodeAsync(
            SigningCode signingCode,
            CancellationToken cancellationToken = default) =>
            await InsertAsync(signingCode, cancellationToken);

        public async ValueTask<List<SigningCode>> SelectSigningCodesByParticipantIdAsync(
            Guid participantId,
            CancellationToken cancellationToken = default) =>
            await SelectAllAsync<SigningCode>(
                signingCode => signingCode.ParticipantId == participantId, cancellationToken);

        public async ValueTask<SigningCode> SelectSigningCodeByIdAsync(
            Guid signingCodeId,
            CancellationToken cancellationToken = default) =>
            await SelectAsync<SigningCode>(
                signingCode => signingCode.Id == signingCodeId, cancellationToken);

        public async ValueTask<SigningCode> UpdateSigningCodeAsync(
            SigningCode signingCode,
            SigningCode storageSigningCode,
            CancellationToken cancellationToken = default) =>
            await UpdateAsync(signingCode, storageSigningCode, cancellationToken);
    }
}
