// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Participants.Exceptions
{
    internal class ParticipantDependencyException : Xeption
    {
        public ParticipantDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
