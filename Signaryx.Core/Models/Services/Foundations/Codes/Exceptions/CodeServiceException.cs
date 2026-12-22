// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Codes.Exceptions
{
    internal class CodeServiceException : Xeption
    {
        public CodeServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
