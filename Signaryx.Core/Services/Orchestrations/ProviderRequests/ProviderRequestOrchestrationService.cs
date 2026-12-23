// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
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
            throw new NotImplementedException();
    }
}
