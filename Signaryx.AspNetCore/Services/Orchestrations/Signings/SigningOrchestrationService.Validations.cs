// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Services.Orchestrations.Signings
{
    internal partial class SigningOrchestrationService
    {
        private static void ValidateSigningActionIsNotNull(SigningAction signingAction)
        {
            if (signingAction is null)
            {
                throw new NullSigningOrchestrationException(
                    message: "Signing action is null.");
            }
        }

        private static void ValidateSignerExists(Participant signer)
        {
            if (signer is null)
            {
                throw new NotFoundSigningOrchestrationException(
                    message: "Couldn't find this participant in the signing session.");
            }
        }

        // Signaryx retrieves a document of any tenant, so the tenant is compared here.
        private static void ValidateDocument(Document document, SigningSession signingSession)
        {
            if (document.TenantId != signingSession.TenantId)
            {
                throw new NotFoundSigningOrchestrationException(
                    message: "Couldn't find the document of the signing session.");
            }
        }

        private static void ValidateIsOpenToRead(SigningSession signingSession)
        {
            if (signingSession.Status is not (SigningSessionStatus.InProgress or SigningSessionStatus.Completed))
            {
                throw new InvalidSigningOrchestrationException(
                    message: "The document can only be read while people sign it, or after everyone signed.");
            }
        }
    }
}
