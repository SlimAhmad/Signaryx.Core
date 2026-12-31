// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Core.Models.Services.Foundations.Codes.Exceptions;

namespace Signaryx.Core.Services.Foundations.Codes
{
    internal partial class CodeService
    {
        private static void ValidateCode(string code) =>
            Validate((Rule: IsInvalid(code), Parameter: nameof(code)));

        private static dynamic IsInvalid(string text) => new
        {
            Condition = String.IsNullOrWhiteSpace(text),
            Message = "Required"
        };

        private static void ValidateOnVerify(string code, string hash)
        {
            Validate(
                (Rule: IsInvalid(code), Parameter: nameof(code)),
                (Rule: IsInvalid(hash), Parameter: nameof(hash)));
        }

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidCodeException =
                new InvalidCodeException(
                    message: "Code is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidCodeException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidCodeException.ThrowIfContainsErrors();
        }
    }
}
