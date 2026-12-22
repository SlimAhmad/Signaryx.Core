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

namespace Signaryx.Core.Services.Processings.Participants
{
    internal partial class ParticipantProcessingService : IParticipantProcessingService
    {
        private readonly IParticipantService participantService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public ParticipantProcessingService(
            IParticipantService participantService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.participantService = participantService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Participant>> EnsureParticipantsAsync(
            Guid signingSessionId,
            List<Participant> participants,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
