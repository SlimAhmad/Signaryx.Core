// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.ProviderSignings.Exceptions
{
    public class ProviderSigningClientValidationException : Xeption
    {
        public ProviderSigningClientValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
