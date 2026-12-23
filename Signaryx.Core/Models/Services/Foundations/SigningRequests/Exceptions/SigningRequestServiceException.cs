// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions
{
    internal class SigningRequestServiceException : Xeption
    {
        public SigningRequestServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
