// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.AspNetCore.Brokers.Loggings;
using Signaryx.AspNetCore.Brokers.Signaryxes;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Services.Foundations.SigningSessions
{
    internal partial class SigningSessionService : ISigningSessionService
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

        public ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(tenantId)),
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(signingSessionId)));

            return await this.signaryxBroker.RetrieveSigningSessionByIdAsync(
                tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<Participant>> RetrieveParticipantsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(tenantId)),
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(signingSessionId)));

            return await this.signaryxBroker.RetrieveParticipantsAsync(
                tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<SignatureField>> RetrieveSignatureFieldsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(tenantId)),
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(signingSessionId)));

            return await this.signaryxBroker.RetrieveSignatureFieldsAsync(
                tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> SignDocumentAsync(
            SigningAction signingAction,
            byte[] signatureImage,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            return await this.signaryxBroker.SignDocumentAsync(
                signingAction, signatureImage, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> DeclineDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            return await this.signaryxBroker.DeclineDocumentAsync(
                signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> ProcessSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningWebhookIsNotNull(signingWebhook);
            Validate((Rule: IsInvalid(tenantId), Parameter: nameof(tenantId)));

            return await this.signaryxBroker.ProcessSigningWebhookAsync(
                tenantId, signingWebhook, cancellationToken);
        }, cancellationToken);

        public ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(tenantId)),
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(signingSessionId)),
                (Rule: IsInvalid(participantId), Parameter: nameof(participantId)));

            return await this.signaryxBroker.RetrieveSigningPageAsync(
                tenantId, signingSessionId, participantId, cancellationToken);
        }, cancellationToken);
    }
}
