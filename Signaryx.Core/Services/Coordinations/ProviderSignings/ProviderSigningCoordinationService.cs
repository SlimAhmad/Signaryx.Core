// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Services.Orchestrations.ProviderRequests;
using Signaryx.Core.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.ProviderSignings
{
    internal partial class ProviderSigningCoordinationService : IProviderSigningCoordinationService
    {
        private readonly IDocumentOrchestrationService documentOrchestrationService;
        private readonly ISigningSessionOrchestrationService signingSessionOrchestrationService;
        private readonly IProviderRequestOrchestrationService providerRequestOrchestrationService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public ProviderSigningCoordinationService(
            IDocumentOrchestrationService documentOrchestrationService,
            ISigningSessionOrchestrationService signingSessionOrchestrationService,
            IProviderRequestOrchestrationService providerRequestOrchestrationService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.documentOrchestrationService = documentOrchestrationService;
            this.signingSessionOrchestrationService = signingSessionOrchestrationService;
            this.providerRequestOrchestrationService = providerRequestOrchestrationService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningSession> SendSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
