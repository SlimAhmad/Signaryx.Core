// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.SigningCodes
{
    internal partial class SigningCodeOrchestrationService
    {
        private static void ValidateParticipantIsNotNull(Participant participant)
        {
            if (participant is null)
            {
                throw new NullSigningCodeOrchestrationException(
                    message: "Participant is null.");
            }
        }
    }
}
