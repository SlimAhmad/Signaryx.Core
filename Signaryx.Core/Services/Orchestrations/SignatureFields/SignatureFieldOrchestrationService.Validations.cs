// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.SignatureFields
{
    internal partial class SignatureFieldOrchestrationService
    {
        private static void ValidateContentIsNotNull(Stream content)
        {
            if (content is null)
            {
                throw new NullSignatureFieldOrchestrationException(
                    message: "PDF content is null.");
            }
        }
    }
}
