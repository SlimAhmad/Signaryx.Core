// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Samples.Api.Models.Services.Foundations.SigningSessions.Exceptions;

namespace Signaryx.Samples.Api.Services.Foundations.SigningSessions
{
    // Signaryx checks the rest, such as dates and whose turn it is. This only checks what the calls can't do without.
    public partial class SigningSessionService
    {
        private static void ValidateSigningSessionIsNotNull(SigningSession signingSession)
        {
            if (signingSession is null)
            {
                throw new NullSigningSessionException(
                    message: "Signing session is null.");
            }
        }

        private static void ValidateParticipantsAreNotNull(List<Participant> participants)
        {
            if (participants is null)
            {
                throw new NullSigningSessionException(
                    message: "List of participants is null.");
            }
        }

        private static void ValidateSignatureFieldsAreNotNull(List<SignatureField> signatureFields)
        {
            if (signatureFields is null)
            {
                throw new NullSigningSessionException(
                    message: "List of signature fields is null.");
            }
        }

        private static void ValidateSigningActionIsNotNull(SigningAction signingAction)
        {
            if (signingAction is null)
            {
                throw new NullSigningSessionException(
                    message: "Signing action is null.");
            }
        }

        private static void ValidateSigningSession(Guid tenantId, Guid signingSessionId)
        {
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(tenantId)),
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(signingSessionId)));
        }

        private static void ValidateSigningWebhook(Guid tenantId, SigningWebhook signingWebhook)
        {
            if (signingWebhook is null)
            {
                throw new NullSigningSessionException(
                    message: "Signing webhook is null.");
            }

            Validate((Rule: IsInvalid(tenantId), Parameter: nameof(tenantId)));
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningSessionException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningSessionException.ThrowIfContainsErrors();
        }
    }
}
