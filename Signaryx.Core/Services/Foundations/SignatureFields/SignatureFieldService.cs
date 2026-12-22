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
using Signaryx.Core.Models.Services.Foundations.SignatureFields;

namespace Signaryx.Core.Services.Foundations.SignatureFields
{
    internal partial class SignatureFieldService : ISignatureFieldService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SignatureFieldService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SignatureField> AddSignatureFieldAsync(
            SignatureField signatureField,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateSignatureFieldOnAddAsync(signatureField);

            return await this.storageBroker.InsertSignatureFieldAsync(
                signatureField, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<SignatureField>> RetrieveSignatureFieldsBySigningSessionIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionId(signingSessionId);

            return await this.storageBroker.SelectSignatureFieldsBySigningSessionIdAsync(
                signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<SignatureField> ModifySignatureFieldAsync(
            SignatureField signatureField,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            await ValidateSignatureFieldOnModifyAsync(signatureField);

            SignatureField storageSignatureField =
                await this.storageBroker.SelectSignatureFieldByIdAsync(
                    signatureField.Id, cancellationToken);

            return await this.storageBroker.UpdateSignatureFieldAsync(
                signatureField, storageSignatureField, cancellationToken);
        }, cancellationToken);
    }
}
