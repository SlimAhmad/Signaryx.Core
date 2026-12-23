// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Brokers.Signaryxes
{
    internal class SignaryxBroker : ISignaryxBroker
    {
        private readonly ISignaryxClient signaryxClient;

        public SignaryxBroker(ISignaryxClient signaryxClient) =>
            this.signaryxClient = signaryxClient;

        public async ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.SigningSessions.RetrieveSigningSessionByIdAsync(
                tenantId, signingSessionId, cancellationToken);
        }

        public async ValueTask<List<Participant>> RetrieveParticipantsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.SigningSessions.RetrieveParticipantsAsync(
                tenantId, signingSessionId, cancellationToken);
        }

        public async ValueTask<List<SignatureField>> RetrieveSignatureFieldsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.SigningSessions.RetrieveSignatureFieldsAsync(
                tenantId, signingSessionId, cancellationToken);
        }

        public async ValueTask<SigningSession> SignDocumentAsync(
            SigningAction signingAction,
            byte[] signatureImage,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.SigningSessions.SignDocumentAsync(
                signingAction, signatureImage, cancellationToken);
        }

        public async ValueTask<SigningSession> DeclineDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.SigningSessions.DeclineDocumentAsync(
                signingAction, cancellationToken);
        }

        public async ValueTask<SigningSession> ProcessSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.ProviderSignings.ProcessSigningWebhookAsync(
                tenantId, signingWebhook, cancellationToken);
        }

        public async ValueTask<DateTimeOffset> SendSigningCodeAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.SigningCodes.SendSigningCodeAsync(
                signingAction, cancellationToken);
        }

        public async ValueTask<Participant> ConfirmSigningCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.SigningCodes.ConfirmSigningCodeAsync(
                signingAction, code, cancellationToken);
        }

        public async ValueTask<Document> RetrieveDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.Documents.RetrieveDocumentByIdAsync(
                documentId, cancellationToken);
        }

        public async ValueTask<Stream> RetrieveDocumentContentAsync(
            Document document,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.Documents.RetrieveDocumentContentAsync(
                document, cancellationToken);
        }

        public async ValueTask<Document> CreateSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                tenantId, signingSessionId, cancellationToken);
        }

        public async ValueTask<Document> CreateProviderSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.ProviderSignings.CreateSignedDocumentAsync(
                tenantId, signingSessionId, cancellationToken);
        }

        public async ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default)
        {
            return await this.signaryxClient.ProviderSignings.RetrieveSigningPageAsync(
                tenantId, signingSessionId, participantId, cancellationToken);
        }
    }
}
