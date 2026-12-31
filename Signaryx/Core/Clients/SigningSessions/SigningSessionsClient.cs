// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Coordinations.SigningRequests;

namespace Signaryx.Core.Clients.SigningSessions
{
    internal partial class SigningSessionsClient : ISigningSessionsClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public SigningSessionsClient(IServiceScopeFactory serviceScopeFactory) =>
            this.serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.CreateSigningSessionAsync(
                    signingSession, participants, signatureFields, cancellationToken),
                cancellationToken);
        }

        public async ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.RetrieveSigningSessionByIdAsync(tenantId, signingSessionId, cancellationToken),
                cancellationToken);
        }

        public async ValueTask<SigningSession> StartSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.StartSigningSessionAsync(signingAction, cancellationToken), cancellationToken);
        }

        public async ValueTask<SigningSession> SignDocumentAsync(
            SigningAction signingAction,
            byte[] signatureImage,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.SignDocumentAsync(signingAction, signatureImage, cancellationToken), cancellationToken);
        }

        public async ValueTask<SigningSession> DeclineDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.DeclineDocumentAsync(signingAction, cancellationToken), cancellationToken);
        }

        public async ValueTask<SigningSession> CancelSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.CancelSigningSessionAsync(signingAction, cancellationToken), cancellationToken);
        }

        public async ValueTask<List<AuditEvent>> RetrieveAuditTrailAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.RetrieveAuditTrailAsync(tenantId, signingSessionId, cancellationToken), cancellationToken);
        }

        public async ValueTask<List<Participant>> RetrieveParticipantsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.RetrieveParticipantsAsync(tenantId, signingSessionId, cancellationToken), cancellationToken);
        }

        public async ValueTask<List<SignatureField>> RetrieveSignatureFieldsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.RetrieveSignatureFieldsAsync(tenantId, signingSessionId, cancellationToken), cancellationToken);
        }

        public async ValueTask<List<SigningSession>> RetrieveSigningSessionsByStatusAsync(
            Guid tenantId,
            SigningSessionStatus status,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.RetrieveSigningSessionsByStatusAsync(tenantId, status, cancellationToken), cancellationToken);
        }

        public async ValueTask<SigningSession> ExpireSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.ExpireSigningSessionAsync(signingAction, cancellationToken), cancellationToken);
        }

        // Every call gets its own services and database context, so one client can serve many requests at once.
        private async ValueTask<T> ExecuteAsync<T>(
            Func<ISigningRequestCoordinationService, ValueTask<T>> operation,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                ISigningRequestCoordinationService signingRequestCoordinationService =
                    serviceScope.ServiceProvider.GetRequiredService<ISigningRequestCoordinationService>();

                return await operation(signingRequestCoordinationService);
            }, cancellationToken);
        }
    }
}
