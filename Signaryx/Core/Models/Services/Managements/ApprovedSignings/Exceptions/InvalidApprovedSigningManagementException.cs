// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Managements.ApprovedSignings.Exceptions
{
    public class InvalidApprovedSigningManagementException : Xeption
    {
        public InvalidApprovedSigningManagementException(string message)
            : base(message)
        { }
    }
}
