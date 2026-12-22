// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Services.Processings.SigningSessions
{
    internal partial class SigningSessionProcessingService : ISigningSessionProcessingService
    {
        private readonly ISigningSessionService signingSessionService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningSessionProcessingService(
            ISigningSessionService signingSessionService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signingSessionService = signingSessionService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningSession> EnsureSigningSessionAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
