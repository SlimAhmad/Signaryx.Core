// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Samples.Blazor.Brokers.Loggings;
using Signaryx.Samples.Blazor.Brokers.Signaryxs;
using Signaryx.Samples.Blazor.Models.Tenants;
using Signaryx.Samples.Blazor.Models.Views.SigningViews;

namespace Signaryx.Samples.Blazor.Services.Views.SigningViews
{
    public partial class SigningViewService : ISigningViewService
    {
        private readonly ISignaryxBroker signaryxBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningViewService(
            ISignaryxBroker signaryxBroker,
            ILoggingBroker loggingBroker)
        {
            this.signaryxBroker = signaryxBroker;
            this.loggingBroker = loggingBroker;
        }

        // This only tells the screen what to show. Signaryx decides again when the person signs.
        public ValueTask<bool> IsTurnAsync(
            SigningView signingView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningView(signingView);

            List<Participant> participants = await this.signaryxBroker.RetrieveParticipantsAsync(
                SampleTenant.Id, signingView.AgreementId, cancellationToken);

            int signingOrder = participants
                .Where(participant => participant.Id == signingView.SignerId)
                    .Select(participant => participant.SigningOrder)
                        .FirstOrDefault();

            return participants.Exists(participant =>
                participant.SigningOrder < signingOrder
                    && participant.Status != ParticipantStatus.Signed) is false;
        }, cancellationToken);

        public ValueTask<DateTimeOffset> SendCodeAsync(
            SigningView signingView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningView(signingView);

            return await this.signaryxBroker.SendSigningCodeAsync(
                MapToSigningAction(signingView), cancellationToken);
        }, cancellationToken);

        public ValueTask<bool> ConfirmCodeAsync(
            SigningView signingView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningViewOnConfirm(signingView);

            await this.signaryxBroker.ConfirmSigningCodeAsync(
                MapToSigningAction(signingView), signingView.Code.Trim(), cancellationToken);

            return true;
        }, cancellationToken);

        public ValueTask<SigningSessionStatus> SignAsync(
            SigningView signingView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningViewOnSign(signingView);

            SigningSession signingSession = await this.signaryxBroker.SignDocumentAsync(
                MapToSigningAction(signingView), signingView.SignatureImage, cancellationToken);

            return signingSession.Status;
        }, cancellationToken);

        public ValueTask<SigningSessionStatus> DeclineAsync(
            SigningView signingView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningViewOnDecline(signingView);

            SigningSession signingSession = await this.signaryxBroker.DeclineDocumentAsync(
                MapToSigningAction(signingView), cancellationToken);

            return signingSession.Status;
        }, cancellationToken);

        private static SigningAction MapToSigningAction(SigningView signingView)
        {
            return new SigningAction
            {
                TenantId = SampleTenant.Id,
                SigningSessionId = signingView.AgreementId,
                ParticipantId = signingView.SignerId,
                ActorId = signingView.SignerEmail,
                Detail = signingView.DeclineReason
            };
        }
    }
}
