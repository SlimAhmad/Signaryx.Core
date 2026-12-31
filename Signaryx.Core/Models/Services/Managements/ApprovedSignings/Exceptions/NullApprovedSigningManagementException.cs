// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Managements.ApprovedSignings.Exceptions
{
    public class NullApprovedSigningManagementException : Xeption
    {
        public NullApprovedSigningManagementException(string message)
            : base(message)
        { }
    }
}
