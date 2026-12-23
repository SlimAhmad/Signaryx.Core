// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Services.Foundations.ProviderRequests;
using Signaryx.Core.Services.Foundations.SignatureFields;
using Signaryx.Core.Services.Foundations.SigningRequests;

namespace Signaryx.Core.Services.Orchestrations.ProviderRequests
{
    internal partial class ProviderRequestOrchestrationService : IProviderRequestOrchestrationService
    {
        private readonly IProviderRequestService providerRequestService;
        private readonly ISignatureFieldService signatureFieldService;
        private readonly ISigningRequestService signingRequestService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public ProviderRequestOrchestrationService(
            IProviderRequestService providerRequestService,
            ISignatureFieldService signatureFieldService,
            ISigningRequestService signingRequestService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.providerRequestService = providerRequestService;
            this.signatureFieldService = signatureFieldService;
            this.signingRequestService = signingRequestService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<ProviderRequest> SendSigningRequestAsync(
            string providerName,
            SigningRequest signingRequest,
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningRequestIsNotNull(signingRequest);
            await ValidateProviderAsync(providerName, cancellationToken);

            ProviderRequest providerRequest =
                await ClaimProviderRequestAsync(providerName, signingRequest, cancellationToken);

            if (providerRequest.Reference is not null)
            {
                return providerRequest;
            }

            List<SignatureField> signatureFields =
                await this.signatureFieldService.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    signingRequest.SigningSessionId, cancellationToken);

            AddFields(signingRequest, signatureFields);

            providerRequest.Reference =
                await this.signingRequestService.SendSigningRequestAsync(
                    signingRequest, content, cancellationToken);

            providerRequest.UpdatedDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            // The vendor has the request now, so this is saved even when the caller stopped waiting.
            return await this.providerRequestService.ModifyProviderRequestAsync(
                providerRequest, CancellationToken.None);
        }, cancellationToken);

        private async ValueTask<ProviderRequest> AddProviderRequestAsync(
            string providerName,
            SigningRequest signingRequest,
            CancellationToken cancellationToken)
        {
            DateTimeOffset currentDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            var providerRequest = new ProviderRequest
            {
                Id = signingRequest.SigningSessionId,
                TenantId = signingRequest.TenantId,
                ProviderName = providerName,
                CreatedDate = currentDate,
                UpdatedDate = currentDate
            };

            return await this.providerRequestService.AddProviderRequestAsync(
                providerRequest, cancellationToken);
        }

        private static void AddFields(SigningRequest signingRequest, List<SignatureField> signatureFields)
        {
            foreach (SigningRequestSigner signer in signingRequest.Signers)
            {
                signer.Fields =
                    signatureFields.Where(signatureField => signatureField.ParticipantId == signer.ParticipantId)
                        .Select(CreateField)
                            .ToList();
            }
        }

        private static SigningRequestField CreateField(SignatureField signatureField)
        {
            return new SigningRequestField
            {
                PageNumber = signatureField.PageNumber,
                Left = signatureField.Left,
                Top = signatureField.Top,
                Width = signatureField.Width,
                Height = signatureField.Height
            };
        }

        // Repeating a request that is already with the vendor changes nothing.
        private async ValueTask<ProviderRequest> ClaimProviderRequestAsync(
            string providerName,
            SigningRequest signingRequest,
            CancellationToken cancellationToken)
        {
            try
            {
                return await AddProviderRequestAsync(providerName, signingRequest, cancellationToken);
            }
            catch (ProviderRequestDependencyValidationException providerRequestDependencyValidationException)
                when (providerRequestDependencyValidationException.InnerException
                    is AlreadyExistsProviderRequestException)
            {
                return await ReclaimProviderRequestAsync(signingRequest, cancellationToken);
            }
        }

        // A request without a reference is still being sent, or its sender stopped halfway.
        private async ValueTask<ProviderRequest> ReclaimProviderRequestAsync(
            SigningRequest signingRequest,
            CancellationToken cancellationToken)
        {
            ProviderRequest providerRequest =
                await this.providerRequestService.RetrieveProviderRequestByIdAsync(
                    signingRequest.SigningSessionId, cancellationToken);

            if (providerRequest.Reference is not null)
            {
                return providerRequest;
            }

            DateTimeOffset currentDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            ValidateIsNotBeingSent(providerRequest, currentDate);
            providerRequest.UpdatedDate = currentDate;

            return await this.providerRequestService.ModifyProviderRequestAsync(
                providerRequest, cancellationToken);
        }

        public ValueTask<SigningReport> RetrieveSigningReportAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ProviderRequest providerRequest =
                await RetrieveSentProviderRequestAsync(signingSessionId, cancellationToken);

            return await this.signingRequestService.RetrieveSigningReportAsync(
                providerRequest.TenantId, providerRequest.Reference, cancellationToken);
        }, cancellationToken);

        private async ValueTask<ProviderRequest> RetrieveSentProviderRequestAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken)
        {
            ProviderRequest providerRequest =
                await this.providerRequestService.RetrieveProviderRequestByIdAsync(
                    signingSessionId, cancellationToken);

            await ValidateProviderAsync(providerRequest.ProviderName, cancellationToken);
            ValidateIsSent(providerRequest);

            return providerRequest;
        }

        public ValueTask<ProviderRequest> CancelSigningRequestAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                ProviderRequest providerRequest =
                    await RetrieveSentProviderRequestAsync(signingSessionId, cancellationToken);

                await this.signingRequestService.CancelSigningRequestAsync(
                    providerRequest.TenantId, providerRequest.Reference, cancellationToken);

                return providerRequest;
            }
            catch (ProviderRequestValidationException providerRequestValidationException)
                when (providerRequestValidationException.InnerException is NotFoundProviderRequestException)
            {
                // The session was never sent, so the vendor has nothing to cancel.
                return null;
            }
        }, cancellationToken);

        public ValueTask<Stream> RetrieveSignedDocumentAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ProviderRequest providerRequest =
                await RetrieveSentProviderRequestAsync(signingSessionId, cancellationToken);

            return await this.signingRequestService.RetrieveSignedDocumentAsync(
                providerRequest.TenantId, providerRequest.Reference, cancellationToken);
        }, cancellationToken);

        public ValueTask<Guid?> ReadSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await this.signingRequestService.ReadSigningWebhookAsync(
                tenantId, signingWebhook, cancellationToken);
        }, cancellationToken);

        public ValueTask<Uri> RetrieveSigningPageAsync(
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            ProviderRequest providerRequest =
                await RetrieveSentProviderRequestAsync(signingSessionId, cancellationToken);

            return await this.signingRequestService.RetrieveSigningPageAsync(
                providerRequest.TenantId, providerRequest.Reference, participantId, cancellationToken);
        }, cancellationToken);
    }
}
