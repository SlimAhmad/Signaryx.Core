// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Avalonia.Models.Services.Foundations.Signings.Exceptions
{
    public class SigningServiceException : Xeption
    {
        public SigningServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
