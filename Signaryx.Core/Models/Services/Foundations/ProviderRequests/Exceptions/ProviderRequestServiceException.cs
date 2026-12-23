// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions
{
    internal class ProviderRequestServiceException : Xeption
    {
        public ProviderRequestServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
