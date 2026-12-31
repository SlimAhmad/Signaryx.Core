// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions
{
    public class NotFoundSigningCodeException : Xeption
    {
        public NotFoundSigningCodeException(string message)
            : base(message)
        { }
    }
}
