// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Processings.Participants.Exceptions;

namespace Signaryx.Core.Services.Processings.Participants
{
    internal partial class ParticipantProcessingService
    {
        private static void ValidateParticipantsAreNotNull(List<Participant> participants)
        {
            if (participants is null || participants.Contains(item: null))
            {
                throw new NullParticipantProcessingException(
                    message: "Participants are null.");
            }
        }
    }
}
