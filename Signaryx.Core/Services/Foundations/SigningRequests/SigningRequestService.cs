// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.SigningProviders;

namespace Signaryx.Core.Services.Foundations.SigningRequests
{
    internal partial class SigningRequestService : ISigningRequestService
    {
        private readonly ISigningProviderBroker signingProviderBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningRequestService(
            ISigningProviderBroker signingProviderBroker,
            ILoggingBroker loggingBroker)
        {
            this.signingProviderBroker = signingProviderBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<string> SendSigningRequestAsync(
            SigningRequest signingRequest,
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningRequest(signingRequest);
            ValidateSigners(signingRequest.Signers);
            ValidateContentIsNotNull(content);

            return await this.signingProviderBroker.SendSigningRequestAsync(
                signingRequest, content, cancellationToken);
        }, cancellationToken);

        public ValueTask<string> RetrieveProviderNameAsync(
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await this.signingProviderBroker.GetProviderNameAsync(cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningReport> RetrieveSigningReportAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateReference(tenantId, reference);

            return await this.signingProviderBroker.RetrieveSigningReportAsync(
                tenantId, reference, cancellationToken);
        }, cancellationToken);

        public ValueTask<string> CancelSigningRequestAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateReference(tenantId, reference);

            await this.signingProviderBroker.CancelSigningRequestAsync(
                tenantId, reference, cancellationToken);

            return reference;
        }, cancellationToken);

        public ValueTask<Stream> RetrieveSignedDocumentAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateReference(tenantId, reference);

            return await this.signingProviderBroker.RetrieveSignedDocumentAsync(
                tenantId, reference, cancellationToken);
        }, cancellationToken);

        public ValueTask<Guid?> ReadSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningWebhook(tenantId, signingWebhook);

            return await this.signingProviderBroker.ReadSigningWebhookAsync(
                tenantId, signingWebhook, cancellationToken);
        }, cancellationToken);

        public ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            string reference,
            Guid participantId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigner(tenantId, reference, participantId);

            return await this.signingProviderBroker.RetrieveSigningPageAsync(
                tenantId, reference, participantId, cancellationToken);
        }, cancellationToken);
    }
}
