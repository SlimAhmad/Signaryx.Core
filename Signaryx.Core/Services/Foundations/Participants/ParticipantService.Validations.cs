// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;

namespace Signaryx.Core.Services.Foundations.Participants
{
    internal partial class ParticipantService
    {
        private static void ValidateParticipantIsNotNull(Participant participant)
        {
            if (participant is null)
            {
                throw new NullParticipantException(
                    message: "Participant is null.");
            }
        }
    }
}
