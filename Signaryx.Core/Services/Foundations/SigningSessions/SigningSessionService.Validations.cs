// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;

namespace Signaryx.Core.Services.Foundations.SigningSessions
{
    internal partial class SigningSessionService
    {
        private static void ValidateSigningSessionIsNotNull(SigningSession signingSession)
        {
            if (signingSession is null)
            {
                throw new NullSigningSessionException(
                    message: "Signing session is null.");
            }
        }
    }
}
