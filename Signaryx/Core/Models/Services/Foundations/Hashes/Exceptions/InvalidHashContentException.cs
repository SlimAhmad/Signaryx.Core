// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Hashes.Exceptions
{
    public class InvalidHashContentException : Xeption
    {
        public InvalidHashContentException(string message)
            : base(message)
        { }
    }
}
