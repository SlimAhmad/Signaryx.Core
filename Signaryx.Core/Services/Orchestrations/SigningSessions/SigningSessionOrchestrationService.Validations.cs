// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.SigningSessions
{
    internal partial class SigningSessionOrchestrationService
    {
        private static void ValidateSigningSessionIsNotNull(SigningSession signingSession)
        {
            if (signingSession is null)
            {
                throw new NullSigningSessionOrchestrationException(
                    message: "Signing session is null.");
            }
        }
    }
}
