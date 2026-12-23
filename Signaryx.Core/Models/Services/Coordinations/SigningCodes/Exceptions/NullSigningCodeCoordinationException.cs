// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.SigningCodes.Exceptions
{
    public class NullSigningCodeCoordinationException : Xeption
    {
        public NullSigningCodeCoordinationException(string message)
            : base(message)
        { }
    }
}
