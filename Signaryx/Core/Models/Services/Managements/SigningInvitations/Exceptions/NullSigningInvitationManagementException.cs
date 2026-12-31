// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Managements.SigningInvitations.Exceptions
{
    public class NullSigningInvitationManagementException : Xeption
    {
        public NullSigningInvitationManagementException(string message)
            : base(message)
        { }
    }
}
