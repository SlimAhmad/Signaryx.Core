// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;

namespace Signaryx.Core.Services.Foundations.SignatureFields
{
    internal partial class SignatureFieldService
    {
        private static void ValidateSignatureFieldIsNotNull(SignatureField signatureField)
        {
            if (signatureField is null)
            {
                throw new NullSignatureFieldException(
                    message: "Signature field is null.");
            }
        }
    }
}
