// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions
{
    public class NullSignatureFieldException : Xeption
    {
        public NullSignatureFieldException(string message)
            : base(message)
        { }
    }
}
