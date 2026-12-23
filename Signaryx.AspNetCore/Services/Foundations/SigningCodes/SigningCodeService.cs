// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Brokers.Loggings;
using Signaryx.AspNetCore.Brokers.Signaryxes;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Services.Foundations.SigningCodes
{
    internal partial class SigningCodeService : ISigningCodeService
    {
        private readonly ISignaryxBroker signaryxBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningCodeService(
            ISignaryxBroker signaryxBroker,
            ILoggingBroker loggingBroker)
        {
            this.signaryxBroker = signaryxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<DateTimeOffset> AddSigningCodeAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Participant> ConfirmSigningCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
