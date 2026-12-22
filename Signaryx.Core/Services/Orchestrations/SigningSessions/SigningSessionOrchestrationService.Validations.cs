// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.SigningSessions
{
    internal partial class SigningSessionOrchestrationService
    {
        private static void ValidateSigningSessionIsNotNull(SigningSession signingSession)
        {
            if (signingSession is null)
            {
                throw new NullSigningSessionOrchestrationException(
                    message: "Signing session is null.");
            }
        }

        private static void ValidateParticipantsAreNotNull(List<Participant> participants)
        {
            if (participants is null || participants.Contains(item: null))
            {
                throw new NullSigningSessionOrchestrationException(
                    message: "Participants are null.");
            }
        }
    }
}
