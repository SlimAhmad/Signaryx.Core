// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.Participants.Exceptions
{
    internal class ParticipantProcessingValidationException : Xeption
    {
        public ParticipantProcessingValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
