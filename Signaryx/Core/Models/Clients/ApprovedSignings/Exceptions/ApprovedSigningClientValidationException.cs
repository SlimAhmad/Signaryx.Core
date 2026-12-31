// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.ApprovedSignings.Exceptions
{
    public class ApprovedSigningClientValidationException : Xeption
    {
        public ApprovedSigningClientValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
