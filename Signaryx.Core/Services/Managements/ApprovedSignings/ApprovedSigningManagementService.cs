// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Coordinations.Approvals;
using Signaryx.Core.Services.Coordinations.ProviderSignings;
using Signaryx.Core.Services.Coordinations.SigningRequests;

namespace Signaryx.Core.Services.Managements.ApprovedSignings
{
    internal partial class ApprovedSigningManagementService : IApprovedSigningManagementService
    {
        private readonly IApprovalCoordinationService approvalCoordinationService;
        private readonly ISigningRequestCoordinationService signingRequestCoordinationService;
        private readonly IProviderSigningCoordinationService providerSigningCoordinationService;
        private readonly ILoggingBroker loggingBroker;

        public ApprovedSigningManagementService(
            IApprovalCoordinationService approvalCoordinationService,
            ISigningRequestCoordinationService signingRequestCoordinationService,
            IProviderSigningCoordinationService providerSigningCoordinationService,
            ILoggingBroker loggingBroker)
        {
            this.approvalCoordinationService = approvalCoordinationService;
            this.signingRequestCoordinationService = signingRequestCoordinationService;
            this.providerSigningCoordinationService = providerSigningCoordinationService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningSession> ApproveAndSendDocumentAsync(
            ApprovedSigning approvedSigning,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
