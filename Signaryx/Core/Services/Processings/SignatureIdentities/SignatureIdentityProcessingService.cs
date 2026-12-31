// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Services.Foundations.SignatureIdentities;

namespace Signaryx.Core.Services.Processings.SignatureIdentities
{
    internal partial class SignatureIdentityProcessingService : ISignatureIdentityProcessingService
    {
        private readonly ISignatureIdentityService signatureIdentityService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SignatureIdentityProcessingService(
            ISignatureIdentityService signatureIdentityService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signatureIdentityService = signatureIdentityService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SignatureIdentity> RevokeSignatureIdentityAsync(
            Guid tenantId,
            Guid signatureIdentityId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOnRevoke(tenantId, signatureIdentityId);

            SignatureIdentity signatureIdentity =
                await this.signatureIdentityService.RetrieveSignatureIdentityByIdAsync(
                    signatureIdentityId, cancellationToken);

            ValidateTenant(signatureIdentity, tenantId);

            if (signatureIdentity.RevokedDate is not null)
            {
                return signatureIdentity;
            }

            signatureIdentity.RevokedDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            return await this.signatureIdentityService.ModifySignatureIdentityAsync(
                signatureIdentity, cancellationToken);
        }, cancellationToken);

        public ValueTask<SignatureIdentity> AddSignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signatureIdentityService.AddSignatureIdentityAsync(
                signatureIdentity, cancellationToken);
        }, cancellationToken);
    }
}
