// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SigningInvitations.Exceptions
{
    public class SigningInvitationClientDependencyException : Xeption
    {
        public SigningInvitationClientDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
