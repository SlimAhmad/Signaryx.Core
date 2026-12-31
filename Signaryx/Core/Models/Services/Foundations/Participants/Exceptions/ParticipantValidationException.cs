// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Participants.Exceptions
{
    internal class ParticipantValidationException : Xeption
    {
        public ParticipantValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
