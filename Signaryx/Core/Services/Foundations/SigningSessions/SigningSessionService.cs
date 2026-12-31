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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Services.Foundations.SigningSessions
{
    internal partial class SigningSessionService : ISigningSessionService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningSessionService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningSession> AddSigningSessionAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateSigningSessionOnAddAsync(signingSession);

            return await this.storageBroker.InsertSigningSessionAsync(
                signingSession, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionId(signingSessionId);

            SigningSession maybeSigningSession =
                await this.storageBroker.SelectSigningSessionByIdAsync(
                    signingSessionId, cancellationToken);

            ValidateSigningSessionIsFound(maybeSigningSession, signingSessionId);

            return maybeSigningSession;
        }, cancellationToken);

        public ValueTask<SigningSession> ModifySigningSessionAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateSigningSessionOnModifyAsync(signingSession);

            SigningSession maybeSigningSession =
                await this.storageBroker.SelectSigningSessionByIdAsync(
                    signingSession.Id, cancellationToken);

            ValidateSigningSessionIsFound(maybeSigningSession, signingSession.Id);
            ValidateAgainstStorageSigningSession(signingSession, maybeSigningSession);

            return await this.storageBroker.UpdateSigningSessionAsync(
                signingSession, maybeSigningSession, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<SigningSession>> RetrieveSigningSessionsByStatusAsync(
            Guid tenantId,
            SigningSessionStatus status,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTenantId(tenantId);

            return await this.storageBroker.SelectSigningSessionsByStatusAsync(
                tenantId, status, cancellationToken);
        }, cancellationToken);
    }
}
