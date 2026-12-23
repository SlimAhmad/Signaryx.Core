// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Participants;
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
            throw new NotImplementedException();
    }
}
