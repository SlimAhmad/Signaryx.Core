// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Abstractions.SigningProviders
{
    /// <summary>
    /// Lets a signing vendor collect the signatures of a signing session. It holds the credentials of the
    /// vendor, and can use other ones for each tenant.
    /// </summary>
    public interface ISigningProvider
    {
        /// <summary>The name that signing sessions use to choose this vendor. It never changes.</summary>
        string Name { get; }

        /// <summary>
        /// Sends a document to its signers and returns the vendor's own id of the request. A repeated call
        /// for the same signing session returns the existing request and sends nothing.
        /// It must finish or give up within two minutes, because Signaryx may repeat it after that.
        /// </summary>
        /// <exception cref="Exceptions.SigningProviderValidationException">
        /// The vendor refused the document or a signer.
        /// </exception>
        /// <exception cref="Exceptions.SigningProviderDependencyException">
        /// The vendor failed or refused the credentials.
        /// </exception>
        ValueTask<string> SendSigningRequestAsync(
            SigningRequest signingRequest,
            Stream content,
            CancellationToken cancellationToken = default);

        /// <exception cref="Exceptions.SigningProviderValidationException">
        /// The vendor does not know the request.
        /// </exception>
        /// <exception cref="Exceptions.SigningProviderDependencyException">
        /// The vendor failed or refused the credentials.
        /// </exception>
        ValueTask<SigningReport> RetrieveSigningReportAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default);

        /// <summary>Stops a request. Does nothing when it was stopped before.</summary>
        /// <exception cref="Exceptions.SigningProviderValidationException">
        /// The vendor does not know the request, or everyone already answered it.
        /// </exception>
        /// <exception cref="Exceptions.SigningProviderDependencyException">
        /// The vendor failed or refused the credentials.
        /// </exception>
        ValueTask CancelSigningRequestAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Opens the signed PDF of a completed request. The stream can seek, and the caller disposes it.
        /// </summary>
        /// <exception cref="Exceptions.SigningProviderValidationException">
        /// The request is unknown or not completed.
        /// </exception>
        /// <exception cref="Exceptions.SigningProviderDependencyException">
        /// The vendor failed or refused the credentials.
        /// </exception>
        ValueTask<Stream> RetrieveSignedDocumentAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks that a message really comes from the vendor, and returns the id of the signing session it
        /// is about. Returns null when it is about something else.
        /// </summary>
        /// <exception cref="Exceptions.SigningProviderValidationException">
        /// The message does not come from the vendor or is too old.
        /// </exception>
        /// <exception cref="Exceptions.SigningProviderDependencyException">
        /// The vendor failed or refused the credentials.
        /// </exception>
        ValueTask<Guid?> ReadSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Finds the page on which one person signs. Whoever has the address can sign for that person.
        /// </summary>
        /// <exception cref="Exceptions.SigningProviderValidationException">
        /// The vendor does not know the request or the person.
        /// </exception>
        /// <exception cref="Exceptions.SigningProviderDependencyException">
        /// The vendor failed or refused the credentials.
        /// </exception>
        ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            string reference,
            Guid participantId,
            CancellationToken cancellationToken = default);
    }
}
