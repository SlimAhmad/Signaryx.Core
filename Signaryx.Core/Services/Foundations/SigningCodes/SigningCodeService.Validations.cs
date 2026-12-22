// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;

namespace Signaryx.Core.Services.Foundations.SigningCodes
{
    internal partial class SigningCodeService
    {
        private static void ValidateSigningCodeIsNotNull(SigningCode signingCode)
        {
            if (signingCode is null)
            {
                throw new NullSigningCodeException(
                    message: "Signing code is null.");
            }
        }
    }
}
