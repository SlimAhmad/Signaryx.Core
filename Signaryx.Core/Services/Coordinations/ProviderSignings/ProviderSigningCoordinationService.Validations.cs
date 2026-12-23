// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.ProviderSignings
{
    internal partial class ProviderSigningCoordinationService
    {
        private static void ValidateSigningActionIsNotNull(SigningAction signingAction)
        {
            if (signingAction is null)
            {
                throw new NullProviderSigningCoordinationException(
                    message: "Signing action is null.");
            }
        }

        private static void ValidateHasProvider(SigningSession signingSession)
        {
            Validate(
                (Rule: IsMissing(signingSession.ProviderName),
                Parameter: nameof(SigningSession.ProviderName)));
        }

        private static dynamic IsMissing(string providerName) => new
        {
            Condition = providerName is null,
            Message = "Signing session has no provider"
        };

        // The signatures belong to exactly the file that the session was created for.
        private static void ValidateDocument(Document document, SigningSession signingSession)
        {
            Validate(
                (Rule: IsNotSameTenant(document.TenantId, signingSession.TenantId),
                Parameter: nameof(SigningSession.TenantId)),

                (Rule: IsNotSameHash(document.Hash, signingSession.DocumentHash),
                Parameter: nameof(SigningSession.DocumentHash)),

                (Rule: IsNotPdf(document.ContentType),
                Parameter: nameof(SigningSession.DocumentId)));
        }

        private static dynamic IsNotSameTenant(Guid documentTenantId, Guid tenantId) => new
        {
            Condition = documentTenantId != tenantId,
            Message = "Document belongs to another tenant"
        };

        private static dynamic IsNotSameHash(string documentHash, string signedHash) => new
        {
            Condition = documentHash != signedHash,
            Message = "Does not match the document"
        };

        private static dynamic IsNotPdf(string contentType) => new
        {
            Condition = string.Equals(contentType, "application/pdf", StringComparison.OrdinalIgnoreCase) is false,
            Message = "Must be a PDF"
        };

        private static void ValidateIsSent(SigningSession signingSession) =>
            Validate((Rule: IsNotSent(signingSession.Status), Parameter: nameof(SigningSession.Status)));

        private static dynamic IsNotSent(SigningSessionStatus status) => new
        {
            Condition = status is SigningSessionStatus.Created,
            Message = "Signing session is not sent yet"
        };

        private static void ValidateCanCreateSignedDocument(SigningSession signingSession)
        {
            Validate(
                (Rule: IsMissing(signingSession.ProviderName),
                Parameter: nameof(SigningSession.ProviderName)),

                (Rule: IsNotCompleted(signingSession.Status),
                Parameter: nameof(SigningSession.Status)));
        }

        private static dynamic IsNotCompleted(SigningSessionStatus status) => new
        {
            Condition = status is not SigningSessionStatus.Completed,
            Message = "Signing session is not completed"
        };

        private static void ValidateIsAtProvider(SigningSession signingSession)
        {
            Validate(
                (Rule: IsMissing(signingSession.ProviderName),
                Parameter: nameof(SigningSession.ProviderName)),

                (Rule: IsNotInProgress(signingSession.Status),
                Parameter: nameof(SigningSession.Status)));
        }

        private static dynamic IsNotInProgress(SigningSessionStatus status) => new
        {
            Condition = status is not SigningSessionStatus.InProgress,
            Message = "Signing session is not in progress"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidProviderSigningCoordinationException =
                new InvalidProviderSigningCoordinationException(
                    message: "Provider signing is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidProviderSigningCoordinationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidProviderSigningCoordinationException.ThrowIfContainsErrors();
        }
    }
}
