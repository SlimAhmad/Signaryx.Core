// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.SigningRequests
{
    internal partial class SigningRequestCoordinationService : ISigningRequestCoordinationService
    {
        private readonly IDocumentOrchestrationService documentOrchestrationService;
        private readonly ISigningSessionOrchestrationService signingSessionOrchestrationService;
        private readonly ILoggingBroker loggingBroker;

        public SigningRequestCoordinationService(
            IDocumentOrchestrationService documentOrchestrationService,
            ISigningSessionOrchestrationService signingSessionOrchestrationService,
            ILoggingBroker loggingBroker)
        {
            this.documentOrchestrationService = documentOrchestrationService;
            this.signingSessionOrchestrationService = signingSessionOrchestrationService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
