// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateApprovedSigning(approvedSigning);
            SigningSession signingSession = approvedSigning.SigningSession;

            Document stampedDocument =
                await this.approvalCoordinationService.ApproveDocumentAsync(
                    approvedSigning.Approval,
                    approvedSigning.Stamp,
                    stampedDocumentId: signingSession.DocumentId,
                    cancellationToken);

            signingSession.DocumentHash = stampedDocument.Hash;

            SigningSession createdSigningSession =
                await this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    signingSession,
                    approvedSigning.Participants,
                    approvedSigning.SignatureFields,
                    cancellationToken);

            return await SendAsync(createdSigningSession, cancellationToken);
        }, cancellationToken);

        private async ValueTask<SigningSession> SendAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken)
        {
            var signingAction = new SigningAction
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ActorId = signingSession.CreatedBy
            };

            if (signingSession.ProviderName is null)
            {
                return await this.signingRequestCoordinationService.StartSigningSessionAsync(
                    signingAction, cancellationToken);
            }

            return await this.providerSigningCoordinationService.SendSigningSessionAsync(
                signingAction, cancellationToken);
        }
    }
}
