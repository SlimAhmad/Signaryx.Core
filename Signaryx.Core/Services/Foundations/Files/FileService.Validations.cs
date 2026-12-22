// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using Signaryx.Core.Models.Services.Foundations.Files.Exceptions;

namespace Signaryx.Core.Services.Foundations.Files
{
    internal partial class FileService
    {
        private static void ValidateFileOnAdd(string filePath, Stream content)
        {
            ValidateContentIsNotNull(content);

            Validate(
                (Rule: IsInvalid(filePath), Parameter: nameof(filePath)),
                (Rule: IsNotReadable(content), Parameter: nameof(Stream.CanRead)),
                (Rule: IsEmpty(content), Parameter: nameof(Stream.Length)),
                (Rule: IsNotAtStart(content), Parameter: nameof(Stream.Position)));
        }

        private static void ValidateFileReference(string fileReference) =>
            Validate((Rule: IsInvalid(fileReference), Parameter: nameof(fileReference)));

        private static void ValidateContentIsNotNull(Stream content)
        {
            if (content is null)
            {
                throw new NullFileContentException(
                    message: "File content is null.");
            }
        }

        private static dynamic IsInvalid(string text) => new
        {
            Condition = String.IsNullOrWhiteSpace(text),
            Message = "Required"
        };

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
            var invalidFileException =
                new InvalidFileException(
                    message: "File is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidFileException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidFileException.ThrowIfContainsErrors();
        }
    }
}
