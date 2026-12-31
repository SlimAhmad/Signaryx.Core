// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Managements.SigningInvitations.Exceptions
{
    internal class SigningInvitationManagementValidationException : Xeption
    {
        public SigningInvitationManagementValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
