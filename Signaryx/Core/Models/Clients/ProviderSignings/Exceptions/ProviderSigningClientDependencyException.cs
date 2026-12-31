// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.ProviderSignings.Exceptions
{
    public class ProviderSigningClientDependencyException : Xeption
    {
        public ProviderSigningClientDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
