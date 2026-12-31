// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions
{
    internal class SignatureFieldDependencyException : Xeption
    {
        public SignatureFieldDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
