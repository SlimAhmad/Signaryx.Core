// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions
{
    public class InvalidProviderRequestException : Xeption
    {
        public InvalidProviderRequestException(string message)
            : base(message)
        { }
    }
}
