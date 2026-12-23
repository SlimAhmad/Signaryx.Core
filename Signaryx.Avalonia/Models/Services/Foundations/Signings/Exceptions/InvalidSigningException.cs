// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Avalonia.Models.Services.Foundations.Signings.Exceptions
{
    public class InvalidSigningException : Xeption
    {
        public InvalidSigningException(string message)
            : base(message)
        { }
    }
}
