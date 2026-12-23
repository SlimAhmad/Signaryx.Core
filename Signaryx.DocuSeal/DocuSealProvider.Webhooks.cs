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

            throw new NotImplementedException();
        }
    }
}
