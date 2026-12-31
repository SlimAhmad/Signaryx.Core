// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Orchestrations.SigningCodes;
using Signaryx.Core.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.SigningCodes
{
    internal partial class SigningCodeCoordinationService : ISigningCodeCoordinationService
    {
        private readonly ISigningSessionOrchestrationService signingSessionOrchestrationService;
        private readonly ISigningCodeOrchestrationService signingCodeOrchestrationService;
        private readonly ILoggingBroker loggingBroker;

        public SigningCodeCoordinationService(
            ISigningSessionOrchestrationService signingSessionOrchestrationService,
            ISigningCodeOrchestrationService signingCodeOrchestrationService,
            ILoggingBroker loggingBroker)
        {
            this.signingSessionOrchestrationService = signingSessionOrchestrationService;
            this.signingCodeOrchestrationService = signingCodeOrchestrationService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<DateTimeOffset> SendSigningCodeAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            Participant signer =
                await this.signingSessionOrchestrationService.RetrieveSignerAsync(
                    signingAction, cancellationToken);

            return await this.signingCodeOrchestrationService.SendSigningCodeAsync(
                signer, cancellationToken);
        }, cancellationToken);

        public ValueTask<Participant> ConfirmSigningCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            Participant signer =
                await this.signingSessionOrchestrationService.RetrieveSignerAsync(
                    signingAction, cancellationToken);

            await this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                signer.Id, code, cancellationToken);

            return await this.signingSessionOrchestrationService.ConfirmSignerAsync(
                signingAction, cancellationToken);
        }, cancellationToken);
    }
}
