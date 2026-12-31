// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningProviders.Exceptions;

namespace Signaryx.Core.Brokers.SigningProviders
{
    // Stands in when the application gave no vendor, so everything except vendor signing still works.
    internal class MissingSigningProvider : ISigningProvider
    {
        public string Name =>
            throw CreateException();

        public ValueTask<string> SendSigningRequestAsync(
            SigningRequest signingRequest,
            Stream content,
            CancellationToken cancellationToken = default) =>
            throw CreateException();

        public ValueTask<SigningReport> RetrieveSigningReportAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
            throw CreateException();

        public ValueTask CancelSigningRequestAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
            throw CreateException();

        public ValueTask<Stream> RetrieveSignedDocumentAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
            throw CreateException();

        public ValueTask<Guid?> ReadSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
            throw CreateException();

        public ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            string reference,
            Guid participantId,
            CancellationToken cancellationToken = default) =>
            throw CreateException();

        private static SigningProviderDependencyException CreateException()
        {
            return new SigningProviderDependencyException(
                message: "No signing provider is set up. Call AddDocuSeal or UseSigningProvider," +
                    " or pass one to the SignaryxClient constructor.");
        }
    }
}
