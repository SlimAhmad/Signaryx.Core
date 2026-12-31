// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using Signaryx.Core.Models.Services.Foundations.Hashes.Exceptions;

namespace Signaryx.Core.Services.Foundations.Hashes
{
    internal partial class HashService
    {
        private static void ValidateContent(Stream content)
        {
            ValidateContentIsNotNull(content);

            Validate(
                (Rule: IsNotReadable(content), Parameter: nameof(Stream.CanRead)),
                (Rule: IsEmpty(content), Parameter: nameof(Stream.Length)),
                (Rule: IsNotAtStart(content), Parameter: nameof(Stream.Position)));
        }

        private static void ValidateContentIsNotNull(Stream content)
        {
            if (content is null)
            {
                throw new NullHashContentException(
                    message: "Hash content is null.");
            }
        }

        private static dynamic IsNotReadable(Stream content) => new
        {
            Condition = content.CanRead is false,
            Message = "Stream must be readable"
        };

        private static dynamic IsEmpty(Stream content) => new
        {
            Condition = content.CanSeek && content.Length == 0,
            Message = "Content is required"
        };

        private static dynamic IsNotAtStart(Stream content) => new
        {
            Condition = content.CanSeek && content.Position != 0,
            Message = "Stream must be at its start"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidHashContentException =
                new InvalidHashContentException(
                    message: "Hash content is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidHashContentException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidHashContentException.ThrowIfContainsErrors();
        }
    }
}
