// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;

namespace Signaryx.Core.Services.Foundations.SigningCodes
{
    internal partial class SigningCodeService : ISigningCodeService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningCodeService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningCode> AddSigningCodeAsync(
            SigningCode signingCode,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateSigningCodeOnAddAsync(signingCode);

            return await this.storageBroker.InsertSigningCodeAsync(
                signingCode, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<SigningCode>> RetrieveSigningCodesByParticipantIdAsync(
            Guid participantId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateParticipantId(participantId);

            return await this.storageBroker.SelectSigningCodesByParticipantIdAsync(
                participantId, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningCode> ModifySigningCodeAsync(
            SigningCode signingCode,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateSigningCodeOnModifyAsync(signingCode);

            SigningCode maybeSigningCode =
                await this.storageBroker.SelectSigningCodeByIdAsync(
                    signingCode.Id, cancellationToken);

            ValidateSigningCodeIsFound(maybeSigningCode, signingCode.Id);
            ValidateAgainstStorageSigningCode(signingCode, maybeSigningCode);

            return await this.storageBroker.UpdateSigningCodeAsync(
                signingCode, maybeSigningCode, cancellationToken);
        }, cancellationToken);
    }
}
