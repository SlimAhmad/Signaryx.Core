// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Codes.Exceptions
{
    public class InvalidCodeException : Xeption
    {
        public InvalidCodeException(string message)
            : base(message)
        { }
    }
}
