// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;

namespace Signaryx.Core.Services.Foundations.SignatureIdentities
{
    internal partial class SignatureIdentityService
    {
        private static void ValidateSignatureIdentityIsNotNull(SignatureIdentity signatureIdentity)
        {
            if (signatureIdentity is null)
            {
                throw new NullSignatureIdentityException(
                    message: "Signature identity is null.");
            }
        }
    }
}
