// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Managements.ApprovedSignings.Exceptions
{
    internal class ApprovedSigningManagementDependencyException : Xeption
    {
        public ApprovedSigningManagementDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
