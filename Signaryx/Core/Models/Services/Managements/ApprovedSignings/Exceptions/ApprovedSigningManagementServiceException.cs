// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Managements.ApprovedSignings.Exceptions
{
    internal class ApprovedSigningManagementServiceException : Xeption
    {
        public ApprovedSigningManagementServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
