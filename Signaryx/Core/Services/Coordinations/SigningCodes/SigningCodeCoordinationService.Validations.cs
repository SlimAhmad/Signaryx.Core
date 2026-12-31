// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Coordinations.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.SigningCodes
{
    internal partial class SigningCodeCoordinationService
    {
        private static void ValidateSigningActionIsNotNull(SigningAction signingAction)
        {
            if (signingAction is null)
            {
                throw new NullSigningCodeCoordinationException(
                    message: "Signing action is null.");
            }
        }
    }
}
