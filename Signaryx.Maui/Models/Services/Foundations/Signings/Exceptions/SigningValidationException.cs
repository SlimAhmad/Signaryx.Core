// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Maui.Models.Services.Foundations.Signings.Exceptions
{
    public class SigningValidationException : Xeption
    {
        public SigningValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
