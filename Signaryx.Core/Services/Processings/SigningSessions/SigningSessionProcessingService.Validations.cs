// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions;

namespace Signaryx.Core.Services.Processings.SigningSessions
{
    internal partial class SigningSessionProcessingService
    {
        private static void ValidateSigningSessionIsNotNull(SigningSession signingSession)
        {
            if (signingSession is null)
            {
                throw new NullSigningSessionProcessingException(
                    message: "Signing session is null.");
            }
        }
    }
}
