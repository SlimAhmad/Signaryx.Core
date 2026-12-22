// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.Participants.Exceptions
{
    public class NotFoundParticipantProcessingException : Xeption
    {
        public NotFoundParticipantProcessingException(string message)
            : base(message)
        { }
    }
}
