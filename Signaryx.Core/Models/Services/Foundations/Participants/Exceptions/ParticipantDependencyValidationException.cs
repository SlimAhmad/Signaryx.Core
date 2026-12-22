// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Participants.Exceptions
{
    internal class ParticipantDependencyValidationException : Xeption
    {
        public ParticipantDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
