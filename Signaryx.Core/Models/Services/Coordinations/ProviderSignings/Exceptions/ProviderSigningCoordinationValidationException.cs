// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions
{
    internal class ProviderSigningCoordinationValidationException : Xeption
    {
        public ProviderSigningCoordinationValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
