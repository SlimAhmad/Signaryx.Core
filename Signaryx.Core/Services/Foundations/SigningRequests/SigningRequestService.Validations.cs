// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions;

namespace Signaryx.Core.Services.Foundations.SigningRequests
{
    internal partial class SigningRequestService
    {
        private static void ValidateSigningRequestIsNotNull(SigningRequest signingRequest)
        {
            if (signingRequest is null)
            {
                throw new NullSigningRequestException(
                    message: "Signing request is null.");
            }
        }
    }
}
