// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.DocuSeal.Models.Exceptions;
using Signaryx.DocuSeal.Models.Webhooks;

namespace Signaryx.DocuSeal
{
    public partial class DocuSealProvider
    {
        private const string SignatureHeader = "X-Docuseal-Signature";
        private static readonly TimeSpan maximumWebhookAge = TimeSpan.FromMinutes(5);

        private static Guid? ReadSigningSessionId(string body)
        {
            WebhookData data = JsonSerializer.Deserialize<WebhookEvent>(body, serializerOptions)?.Data;

            string[] externalIds =
            [
                data?.ExternalId,
                .. data?.Submitters?.Select(submitter => submitter.ExternalId) ?? []
            ];

            foreach (string externalId in externalIds)
            {
                if (TryReadExternalId(externalId, out Guid signingSessionId, out _))
                {
                    return signingSessionId;
                }
            }

            return null;
        }

        private static void ValidateWebhookIsNotNull(SigningWebhook signingWebhook)
        {
            if (signingWebhook?.Body is null || signingWebhook.Headers is null)
            {
                throw new InvalidDocuSealWebhookException(message: "Webhook body and headers are required.");
            }
        }

        private static void ValidateWebhookSecret(DocuSealAccount account)
        {
            if (string.IsNullOrWhiteSpace(account.WebhookSecret))
            {
                throw new InvalidDocuSealAccountException(message: "DocuSeal webhook secret is required.");
            }
        }

        private static void ValidateWebhookSignature(SigningWebhook signingWebhook, string webhookSecret)
        {
            string header = signingWebhook.Headers
                .FirstOrDefault(header => SignatureHeader.Equals(header.Key, StringComparison.OrdinalIgnoreCase))
                .Value;

            string[] parts = header?.Split('.', count: 2) ?? [];

            if (parts.Length != 2 || IsSignatureValid(parts[0], parts[1], signingWebhook.Body, webhookSecret) is false)
            {
                throw new InvalidDocuSealWebhookException(message: "Webhook signature is not valid.");
            }

            ValidateWebhookAge(timestamp: parts[0]);
        }

        private static bool IsSignatureValid(string timestamp, string signature, string body, string webhookSecret)
        {
            byte[] expectedHash = HMACSHA256.HashData(
                key: Encoding.UTF8.GetBytes(webhookSecret),
                source: Encoding.UTF8.GetBytes($"{timestamp}.{body}"));

            return CryptographicOperations.FixedTimeEquals(
                left: Encoding.UTF8.GetBytes(Convert.ToHexStringLower(expectedHash)),
                right: Encoding.UTF8.GetBytes(signature));
        }

        private static void ValidateWebhookAge(string timestamp)
        {
            bool isNumber = long.TryParse(
                timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out long seconds);

            double age = Math.Abs(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - (double)seconds);

            if (isNumber is false || age > maximumWebhookAge.TotalSeconds)
            {
                throw new InvalidDocuSealWebhookException(message: "Webhook is too old.");
            }
        }
    }
}
