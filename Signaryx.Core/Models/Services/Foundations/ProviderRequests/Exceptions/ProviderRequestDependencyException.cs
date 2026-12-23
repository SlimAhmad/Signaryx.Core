// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions
{
    internal class ProviderRequestDependencyException : Xeption
    {
        public ProviderRequestDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
