// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Samples.Api.Models.Services.Foundations.Documents.Exceptions;

namespace Signaryx.Samples.Api.Services.Foundations.Documents
{
    // Signaryx checks the rest, such as the hash and the version. This only checks what the calls can't do without.
    public partial class DocumentService
    {
        private static void ValidateDocumentIsNotNull(Document document)
        {
            if (document is null)
            {
                throw new NullDocumentException(
                    message: "Document is null.");
            }
        }

        private static void ValidateContentIsNotNull(Stream content)
        {
            if (content is null)
            {
                throw new NullDocumentException(
                    message: "Document content is null.");
            }
        }

        private static void ValidateSigningSession(Guid tenantId, Guid signingSessionId)
        {
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(tenantId)),
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(signingSessionId)));
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidDocumentException =
                new InvalidDocumentException(
                    message: "Document request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidDocumentException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidDocumentException.ThrowIfContainsErrors();
        }
    }
}
