// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.Participants.Exceptions
{
    public class NullParticipantProcessingException : Xeption
    {
        public NullParticipantProcessingException(string message)
            : base(message)
        { }
    }
}
