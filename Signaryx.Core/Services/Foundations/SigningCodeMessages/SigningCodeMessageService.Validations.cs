// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Abstractions.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodeMessages.Exceptions;

namespace Signaryx.Core.Services.Foundations.SigningCodeMessages
{
    internal partial class SigningCodeMessageService
    {
        private static void ValidateSigningCodeMessageIsNotNull(SigningCodeMessage signingCodeMessage)
        {
            if (signingCodeMessage is null)
            {
                throw new NullSigningCodeMessageException(
                    message: "Signing code message is null.");
            }
        }
    }
}
