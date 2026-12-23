// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.AspNetCore.Brokers.Loggings;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings;
using Signaryx.AspNetCore.Services.Foundations.Documents;
using Signaryx.AspNetCore.Services.Foundations.SigningCodes;
using Signaryx.AspNetCore.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Services.Orchestrations.Signings
{
    internal partial class SigningOrchestrationService : ISigningOrchestrationService
    {
        private readonly IDocumentService documentService;
        private readonly ISigningSessionService signingSessionService;
        private readonly ISigningCodeService signingCodeService;
        private readonly ILoggingBroker loggingBroker;

        public SigningOrchestrationService(
            IDocumentService documentService,
            ISigningSessionService signingSessionService,
            ISigningCodeService signingCodeService,
            ILoggingBroker loggingBroker)
        {
            this.documentService = documentService;
            this.signingSessionService = signingSessionService;
            this.signingCodeService = signingCodeService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Signing> RetrieveSigningAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<SigningDocument> RetrieveSigningDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<DateTimeOffset> AddSigningCodeAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Signing> ConfirmSigningCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Signing> SignDocumentAsync(
            SigningAction signingAction,
            byte[] signatureImage,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Signing> DeclineDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<SigningSession> ProcessSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
