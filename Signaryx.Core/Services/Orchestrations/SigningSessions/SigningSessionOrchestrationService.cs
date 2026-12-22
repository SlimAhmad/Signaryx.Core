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
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Services.Processings.AuditEvents;
using Signaryx.Core.Services.Processings.Participants;
using Signaryx.Core.Services.Processings.SigningSessions;

namespace Signaryx.Core.Services.Orchestrations.SigningSessions
{
    internal partial class SigningSessionOrchestrationService : ISigningSessionOrchestrationService
    {
        private readonly ISigningSessionProcessingService signingSessionProcessingService;
        private readonly IParticipantProcessingService participantProcessingService;
        private readonly IAuditEventProcessingService auditEventProcessingService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningSessionOrchestrationService(
            ISigningSessionProcessingService signingSessionProcessingService,
            IParticipantProcessingService participantProcessingService,
            IAuditEventProcessingService auditEventProcessingService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signingSessionProcessingService = signingSessionProcessingService;
            this.participantProcessingService = participantProcessingService;
            this.auditEventProcessingService = auditEventProcessingService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
