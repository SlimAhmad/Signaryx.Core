// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Hashes.Exceptions
{
    internal class HashServiceException : Xeption
    {
        public HashServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
