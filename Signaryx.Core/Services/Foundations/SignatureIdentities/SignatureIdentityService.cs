// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;

namespace Signaryx.Core.Services.Foundations.SignatureIdentities
{
    internal partial class SignatureIdentityService : ISignatureIdentityService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SignatureIdentityService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SignatureIdentity> AddSignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateSignatureIdentityOnAddAsync(signatureIdentity);

            return await this.storageBroker.InsertSignatureIdentityAsync(
                signatureIdentity, cancellationToken);
        }, cancellationToken);

        public ValueTask<SignatureIdentity> RetrieveSignatureIdentityByIdAsync(
            Guid signatureIdentityId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSignatureIdentityId(signatureIdentityId);

            SignatureIdentity maybeSignatureIdentity =
                await this.storageBroker.SelectSignatureIdentityByIdAsync(
                    signatureIdentityId, cancellationToken);

            ValidateSignatureIdentityIsFound(maybeSignatureIdentity, signatureIdentityId);

            return maybeSignatureIdentity;
        }, cancellationToken);

        public ValueTask<SignatureIdentity> ModifySignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateSignatureIdentityOnModifyAsync(signatureIdentity);

            SignatureIdentity maybeSignatureIdentity =
                await this.storageBroker.SelectSignatureIdentityByIdAsync(
                    signatureIdentity.Id, cancellationToken);

            ValidateSignatureIdentityIsFound(maybeSignatureIdentity, signatureIdentity.Id);
            ValidateAgainstStorageSignatureIdentity(signatureIdentity, maybeSignatureIdentity);

            return await this.storageBroker.UpdateSignatureIdentityAsync(
                signatureIdentity, cancellationToken);
        }, cancellationToken);
    }
}
