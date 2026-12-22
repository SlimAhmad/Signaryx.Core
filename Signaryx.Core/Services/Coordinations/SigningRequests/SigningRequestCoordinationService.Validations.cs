// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.SigningRequests
{
    internal partial class SigningRequestCoordinationService
    {
        private static void ValidateSigningSessionIsNotNull(SigningSession signingSession)
        {
            if (signingSession is null)
            {
                throw new NullSigningRequestCoordinationException(
                    message: "Signing session is null.");
            }
        }

        // People sign exactly one file, so a session never carries over to other content.
        private static void ValidateDocument(Document document, SigningSession signingSession)
        {
            Validate(
                (Rule: IsNotSameTenant(document.TenantId, signingSession.TenantId),
                Parameter: nameof(SigningSession.TenantId)),

                (Rule: IsNotSameHash(document.Hash, signingSession.DocumentHash),
                Parameter: nameof(SigningSession.DocumentHash)));
        }

        private static dynamic IsNotSameTenant(Guid documentTenantId, Guid sessionTenantId) => new
        {
            Condition = documentTenantId != sessionTenantId,
            Message = "Document belongs to another tenant"
        };

        private static dynamic IsNotSameHash(string documentHash, string sessionDocumentHash) => new
        {
            Condition = documentHash != sessionDocumentHash,
            Message = "Does not match the document"
        };

        private static void ValidateParticipantsAreNotNull(List<Participant> participants)
        {
            if (participants is null || participants.Contains(item: null))
            {
                throw new NullSigningRequestCoordinationException(
                    message: "Participants are null.");
            }
        }

        private static void ValidateSignatureFieldsAreNotNull(List<SignatureField> signatureFields)
        {
            if (signatureFields is null || signatureFields.Contains(item: null))
            {
                throw new NullSigningRequestCoordinationException(
                    message: "Signature fields are null.");
            }
        }

        private static void ValidateSignatureFields(
            SigningSession signingSession,
            List<Participant> participants,
            List<SignatureField> signatureFields)
        {
            Validate(signatureFields.SelectMany(signatureField =>
                new (dynamic Rule, string Parameter)[]
                {
                    (Rule: IsNotSameSession(signatureField.TenantId, signingSession.TenantId),
                    Parameter: nameof(SignatureField.TenantId)),

                    (Rule: IsNotSameSession(signatureField.SigningSessionId, signingSession.Id),
                    Parameter: nameof(SignatureField.SigningSessionId)),

                    (Rule: IsNotParticipant(signatureField.ParticipantId, participants),
                    Parameter: nameof(SignatureField.ParticipantId))
                }).ToArray());
        }

        private static dynamic IsNotSameSession(Guid signatureFieldValue, Guid signingSessionValue) => new
        {
            Condition = signatureFieldValue != signingSessionValue,
            Message = "Does not match the signing session"
        };

        private static dynamic IsNotParticipant(Guid participantId, List<Participant> participants) => new
        {
            Condition = participants.All(participant => participant.Id != participantId),
            Message = "Is not a participant of the signing session"
        };

        private static void ValidateSigningActionIsNotNull(SigningAction signingAction)
        {
            if (signingAction is null)
            {
                throw new NullSigningRequestCoordinationException(
                    message: "Signing action is null.");
            }
        }

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningRequestCoordinationException =
                new InvalidSigningRequestCoordinationException(
                    message: "Signing request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningRequestCoordinationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningRequestCoordinationException.ThrowIfContainsErrors();
        }
    }
}
