// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningCodeMessages.Exceptions
{
    public class InvalidSigningCodeMessageException : Xeption
    {
        public InvalidSigningCodeMessageException(string message)
            : base(message)
        { }
    }
}
