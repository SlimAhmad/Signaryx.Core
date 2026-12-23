// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions
{
    public class NullSigningRequestException : Xeption
    {
        public NullSigningRequestException(string message)
            : base(message)
        { }
    }
}
