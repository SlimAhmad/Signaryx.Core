// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Signaryx.Core.Models.Services.Managements.SigningInvitations;
using Signaryx.Core.Models.Services.Managements.SigningInvitations.Exceptions;

namespace Signaryx.Core.Services.Managements.SigningInvitations
{
    internal partial class SigningInvitationManagementService
    {
        private static void ValidateSigningInvitation(SigningInvitation signingInvitation)
        {
            ValidateIsNotNull(signingInvitation, name: "Signing invitation");
            ValidateIsNotNull(signingInvitation.Content, name: "Document content");
            ValidateIsNotNull(signingInvitation.Signers, name: "Signers");

            foreach (InvitedSigner signer in signingInvitation.Signers)
            {
                ValidateSigner(signer);
            }

            Validate(
                (Rule: IsInvalid(signingInvitation.Id), Parameter: nameof(SigningInvitation.Id)),
                (Rule: IsInvalid(signingInvitation.TenantId), Parameter: nameof(SigningInvitation.TenantId)),
                (Rule: IsInvalid(signingInvitation.DocumentId), Parameter: nameof(SigningInvitation.DocumentId)),
                (Rule: IsInvalid(signingInvitation.SentBy), Parameter: nameof(SigningInvitation.SentBy)),
                (Rule: IsEmpty(signingInvitation.Signers), Parameter: nameof(SigningInvitation.Signers)));
        }

        private static void ValidateSigner(InvitedSigner signer)
        {
            ValidateIsNotNull(signer, name: "Signer");
            ValidateIsNotNull(signer.Places, name: "Signature places");

            foreach (SignaturePlace place in signer.Places)
            {
                ValidateIsNotNull(place, name: "Signature place");
            }
        }

        private static void ValidateIsNotNull(object input, string name)
        {
            if (input is null)
            {
                throw new NullSigningInvitationManagementException(
                    message: $"{name} is null.");
            }
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Required"
        };

        private static dynamic IsEmpty(List<InvitedSigner> signers) => new
        {
            Condition = signers.Count == 0,
            Message = "At least one signer is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningInvitationManagementException =
                new InvalidSigningInvitationManagementException(
                    message: "Signing invitation is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningInvitationManagementException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningInvitationManagementException.ThrowIfContainsErrors();
        }
    }
}
