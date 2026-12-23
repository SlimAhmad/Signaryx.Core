// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.AspNetCore.Models.Services.Foundations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.AspNetCore.Services.Foundations.Documents
{
    // Signaryx checks the rest, such as whose turn it is. This only checks what the calls can't do without.
    internal partial class DocumentService
    {
        private static void ValidateDocumentIsNotNull(Document document)
        {
            if (document is null)
            {
                throw new NullDocumentException(
                    message: "Document is null.");
            }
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
