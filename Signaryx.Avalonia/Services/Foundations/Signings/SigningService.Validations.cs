// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Avalonia.Models.Services.Foundations.Signings;
using Signaryx.Avalonia.Models.Services.Foundations.Signings.Exceptions;

namespace Signaryx.Avalonia.Services.Foundations.Signings
{
    internal partial class SigningService
    {
        private const int MaximumImageSize = 1024 * 1024;

        // The app opens this address, so it must never be a file or a script.
        private static void ValidateSigningPageAddress(SigningPageAddress signingPageAddress)
        {
            Validate(
                (Rule: IsUnsafe(signingPageAddress.Address), Parameter: nameof(SigningPageAddress.Address)));
        }

        private static (bool Condition, string Message) IsInvalid(string text) =>
            (string.IsNullOrWhiteSpace(text), "Text is required");

        private static (bool Condition, string Message) IsInvalid(byte[] image) =>
            (image is null || image.Length is 0 or > MaximumImageSize, "Image of at most 1 MB is required");

        private static (bool Condition, string Message) IsUnsafe(Uri address) =>
            (IsSafe(address) is false, "Address must start with https");

        private static bool IsSafe(Uri address) =>
            address is { IsAbsoluteUri: true }
            && (address.Scheme == Uri.UriSchemeHttps || IsOnThisDevice(address));

        private static bool IsOnThisDevice(Uri address) =>
            address.Scheme == Uri.UriSchemeHttp && address.IsLoopback;

        private static void Validate(params ((bool Condition, string Message) Rule, string Parameter)[] validations)
        {
            var invalidSigningException =
                new InvalidSigningException(
                    message: "Signing is invalid, fix the errors and try again.");

            foreach (((bool Condition, string Message) rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningException.ThrowIfContainsErrors();
        }
    }
}
