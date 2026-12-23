// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Services.Foundations.Codes;
using Signaryx.Core.Services.Foundations.SigningCodeMessages;
using Signaryx.Core.Services.Foundations.SigningCodes;

namespace Signaryx.Core.Services.Orchestrations.SigningCodes
{
    internal partial class SigningCodeOrchestrationService : ISigningCodeOrchestrationService
    {
        private readonly ISigningCodeService signingCodeService;
        private readonly ICodeService codeService;
        private readonly ISigningCodeMessageService signingCodeMessageService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningCodeOrchestrationService(
            ISigningCodeService signingCodeService,
            ICodeService codeService,
            ISigningCodeMessageService signingCodeMessageService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signingCodeService = signingCodeService;
            this.codeService = codeService;
            this.signingCodeMessageService = signingCodeMessageService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<DateTimeOffset> SendSigningCodeAsync(
            Participant participant,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateParticipantIsNotNull(participant);

            List<SigningCode> signingCodes =
                await this.signingCodeService.RetrieveSigningCodesByParticipantIdAsync(
                    participant.Id, cancellationToken);

            DateTimeOffset currentDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            ValidateCanSend(signingCodes, currentDate);
            string code = await this.codeService.GenerateCodeAsync(cancellationToken);
            string hash = await this.codeService.HashCodeAsync(code, cancellationToken);
            SigningCode signingCode = CreateSigningCode(participant, signingCodes, hash, currentDate);

            // Stored first, so every code that reaches a signer can be checked.
            await this.signingCodeService.AddSigningCodeAsync(
                signingCode, cancellationToken);

            await this.signingCodeMessageService.SendSigningCodeMessageAsync(
                CreateSigningCodeMessage(participant, code, signingCode.ExpirationDate), cancellationToken);

            return signingCode.ExpirationDate;
        }, cancellationToken);

        private static SigningCode CreateSigningCode(
            Participant participant,
            List<SigningCode> signingCodes,
            string hash,
            DateTimeOffset currentDate)
        {
            return new SigningCode
            {
                Id = Guid.NewGuid(),
                TenantId = participant.TenantId,
                SigningSessionId = participant.SigningSessionId,
                ParticipantId = participant.Id,
                SendNumber = signingCodes.Count + 1,
                Hash = hash,
                FailedAttempts = 0,
                Status = SigningCodeStatus.Pending,
                AttemptedDate = null,
                ExpirationDate = currentDate.AddMinutes(10),
                CreatedDate = currentDate
            };
        }

        private static SigningCodeMessage CreateSigningCodeMessage(
            Participant participant,
            string code,
            DateTimeOffset expirationDate)
        {
            return new SigningCodeMessage
            {
                TenantId = participant.TenantId,
                SigningSessionId = participant.SigningSessionId,
                ParticipantId = participant.Id,
                Name = participant.Name,
                Email = participant.Email,
                Code = code,
                ExpirationDate = expirationDate
            };
        }

        public ValueTask<SigningCode> ConfirmSigningCodeAsync(
            Guid participantId,
            string code,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOnConfirm(participantId, code);

            List<SigningCode> signingCodes =
                await this.signingCodeService.RetrieveSigningCodesByParticipantIdAsync(
                    participantId, cancellationToken);

            DateTimeOffset currentDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            SigningCode signingCode =
                signingCodes.MaxBy(sentSigningCode => sentSigningCode.CreatedDate);

            ValidateIsUsable(signingCode, currentDate, code);

            bool isCorrect =
                await this.codeService.VerifyCodeAsync(
                    code, signingCode.Hash, cancellationToken);

            signingCode.AttemptedDate = currentDate;

            if (isCorrect)
            {
                signingCode.Status = SigningCodeStatus.Used;
            }
            else
            {
                signingCode.FailedAttempts++;
            }

            // Recorded before the answer is given, so guesses sent at the same moment are all counted.
            SigningCode attemptedSigningCode =
                await this.signingCodeService.ModifySigningCodeAsync(
                    signingCode, cancellationToken);

            ValidateIsCorrect(isCorrect, code);

            return attemptedSigningCode;
        }, cancellationToken);
    }
}
