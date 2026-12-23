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
using Signaryx.Core.Services.Foundations.Participants;
using Signaryx.Core.Services.Foundations.SigningReminders;
using Signaryx.Core.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Services.Orchestrations.SigningReminders
{
    internal partial class SigningReminderOrchestrationService : ISigningReminderOrchestrationService
    {
        private readonly ISigningSessionService signingSessionService;
        private readonly IParticipantService participantService;
        private readonly ISigningReminderService signingReminderService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningReminderOrchestrationService(
            ISigningSessionService signingSessionService,
            IParticipantService participantService,
            ISigningReminderService signingReminderService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signingSessionService = signingSessionService;
            this.participantService = participantService;
            this.signingReminderService = signingReminderService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Participant>> RemindSignersAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
