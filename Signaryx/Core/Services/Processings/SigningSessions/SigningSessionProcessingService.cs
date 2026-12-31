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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Services.Processings.SigningSessions
{
    internal partial class SigningSessionProcessingService : ISigningSessionProcessingService
    {
        private readonly ISigningSessionService signingSessionService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningSessionProcessingService(
            ISigningSessionService signingSessionService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signingSessionService = signingSessionService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningSession> EnsureSigningSessionAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionIsNotNull(signingSession);

            try
            {
                return await this.signingSessionService.AddSigningSessionAsync(
                    signingSession, cancellationToken);
            }
            catch (SigningSessionDependencyValidationException signingSessionDependencyValidationException)
                when (signingSessionDependencyValidationException.InnerException
                    is AlreadyExistsSigningSessionException)
            {
                SigningSession existingSigningSession =
                    await this.signingSessionService.RetrieveSigningSessionByIdAsync(
                        signingSession.Id, cancellationToken);

                ValidateAgainstExistingSigningSession(signingSession, existingSigningSession);

                return existingSigningSession;
            }
        }, cancellationToken);

        public ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionId(signingSessionId);

            return await this.signingSessionService.RetrieveSigningSessionByIdAsync(
                signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> ChangeSigningSessionStatusAsync(
            Guid signingSessionId,
            SigningSessionStatus status,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionId(signingSessionId);

            SigningSession signingSession =
                await this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    signingSessionId, cancellationToken);

            if (signingSession.Status == status)
            {
                return signingSession;
            }

            ValidateStatusChange(signingSession.Status, status);
            signingSession.Status = status;

            signingSession.UpdatedDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            return await this.signingSessionService.ModifySigningSessionAsync(
                signingSession, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<SigningSession>> RetrieveSigningSessionsByStatusAsync(
            Guid tenantId,
            SigningSessionStatus status,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTenantId(tenantId);

            return await this.signingSessionService.RetrieveSigningSessionsByStatusAsync(
                tenantId, status, cancellationToken);
        }, cancellationToken);
    }
}
