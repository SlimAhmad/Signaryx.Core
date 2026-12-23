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

namespace Signaryx.Samples.Api.Brokers.Signaryxes
{
    public partial class SignaryxBroker
    {
        public async ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningSessions.CreateSigningSessionAsync(
                signingSession, participants, signatureFields, cancellationToken);

        public async ValueTask<SigningSession> SendSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.ProviderSignings.SendSigningSessionAsync(
                signingAction, cancellationToken);

        public async ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningSessions.RetrieveSigningSessionByIdAsync(
                tenantId, signingSessionId, cancellationToken);

        public async ValueTask<SigningSession> RefreshSigningSessionAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.ProviderSignings.RefreshSigningSessionAsync(
                tenantId, signingSessionId, cancellationToken);

        public async ValueTask<SigningSession> ProcessSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.ProviderSignings.ProcessSigningWebhookAsync(
                tenantId, signingWebhook, cancellationToken);
    }
}
