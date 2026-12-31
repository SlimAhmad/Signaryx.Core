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
        private const int MaximumImageSize = 1024 * 1024;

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

        private static void ValidateProviderCanSign(
            SigningSession signingSession,
            List<Participant> participants,
            List<SignatureField> signatureFields)
        {
            if (signingSession.ProviderName is null)
            {
                return;
            }

            Validate(
                (Rule: IsMissing(signatureFields, participants),
                Parameter: nameof(SignatureField.ParticipantId)),

                (Rule: IsUnsupported(participants),
                Parameter: nameof(Participant.RequiresCode)));
        }

        private static dynamic IsMissing(
            List<SignatureField> signatureFields,
            List<Participant> participants) => new
        {
            Condition = participants.Exists(participant =>
                signatureFields.Exists(signatureField =>
                    signatureField.ParticipantId == participant.Id) is false),

            Message = "Every participant needs one when a provider handles the signing"
        };

        private static dynamic IsUnsupported(List<Participant> participants) => new
        {
            Condition = participants.Exists(participant => participant.RequiresCode),
            Message = "One-time codes only work for people who sign in Signaryx"
        };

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

        // Checked here too, because an image that cannot be saved must not be found after the signature is recorded.
        private static void ValidateSignatureImage(byte[] signatureImage)
        {
            Validate(
                (Rule: IsInvalid(signatureImage), Parameter: nameof(signatureImage)),
                (Rule: IsTooLarge(signatureImage), Parameter: nameof(signatureImage)));
        }

        private static dynamic IsInvalid(byte[] image) => new
        {
            Condition = image is null || image.Length == 0,
            Message = "Image is required"
        };

        private static dynamic IsTooLarge(byte[] image) => new
        {
            Condition = image?.Length > MaximumImageSize,
            Message = "Must be 1 MB or smaller"
        };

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
