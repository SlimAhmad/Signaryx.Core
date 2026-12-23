// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Clients.ProviderSignings
{
    public interface IProviderSigningsClient
    {
        /// <summary>
        /// Starts a signing session and sends its document to the signing vendor that the session names. The
        /// vendor then emails the signers. Repeat the request when it failed: the document is sent once.
        /// </summary>
        ValueTask<SigningSession> SendSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Asks the vendor who signed or declined, and records it. Call it now and then in case a webhook is
        /// lost.
        /// </summary>
        ValueTask<SigningSession> RefreshSigningSessionAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks that a message comes from the vendor, then refreshes the signing session it is about. Returns
        /// null when the message is about something else.
        /// </summary>
        ValueTask<SigningSession> ProcessSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default);

        /// <summary>Cancels a signing session at the vendor and in Signaryx.</summary>
        ValueTask<SigningSession> CancelSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Downloads the vendor's signed PDF of a completed signing session and stores it unchanged as the
        /// document's next version. Repeating the request returns the same document.
        /// </summary>
        ValueTask<Document> CreateSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Finds the vendor's page on which one participant signs, so that an app can open it. Give the address only
        /// to that participant, because whoever has it can sign for them.
        /// </summary>
        ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default);
    }
}
