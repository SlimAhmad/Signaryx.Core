// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Participants.Exceptions
{
    public class InvalidParticipantException : Xeption
    {
        public InvalidParticipantException(string message)
            : base(message)
        { }
    }
}
