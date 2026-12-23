// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningCodeMessages.Exceptions
{
    public class NullSigningCodeMessageException : Xeption
    {
        public NullSigningCodeMessageException(string message)
            : base(message)
        { }
    }
}
