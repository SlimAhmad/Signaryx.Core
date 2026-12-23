// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Samples.Api.Brokers.Loggings;
using Signaryx.Samples.Api.Brokers.Signaryxes;

namespace Signaryx.Samples.Api.Services.Foundations.SigningSessions
{
    public partial class SigningSessionService : ISigningSessionService
    {
        private readonly ISignaryxBroker signaryxBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningSessionService(
            ISignaryxBroker signaryxBroker,
            ILoggingBroker loggingBroker)
        {
            this.signaryxBroker = signaryxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningSession> AddSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionIsNotNull(signingSession);
            ValidateParticipantsAreNotNull(participants);
            ValidateSignatureFieldsAreNotNull(signatureFields);

            return await this.signaryxBroker.CreateSigningSessionAsync(
                signingSession, participants, signatureFields, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> SendSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            return await this.signaryxBroker.SendSigningSessionAsync(
                signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSession(tenantId, signingSessionId);

            return await this.signaryxBroker.RetrieveSigningSessionByIdAsync(
                tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> RefreshSigningSessionAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSession(tenantId, signingSessionId);

            return await this.signaryxBroker.RefreshSigningSessionAsync(
                tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);

        // Null when the message is about something that this application did not send.
        public ValueTask<SigningSession> ProcessSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningWebhook(tenantId, signingWebhook);

            return await this.signaryxBroker.ProcessSigningWebhookAsync(
                tenantId, signingWebhook, cancellationToken);
        }, cancellationToken);
    }
}
