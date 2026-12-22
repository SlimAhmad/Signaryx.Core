// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.Participants.Exceptions
{
    internal class ParticipantProcessingDependencyException : Xeption
    {
        public ParticipantProcessingDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
