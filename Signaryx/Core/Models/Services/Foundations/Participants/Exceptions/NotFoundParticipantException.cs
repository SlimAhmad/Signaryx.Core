// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Participants.Exceptions
{
    public class NotFoundParticipantException : Xeption
    {
        public NotFoundParticipantException(string message)
            : base(message)
        { }
    }
}
