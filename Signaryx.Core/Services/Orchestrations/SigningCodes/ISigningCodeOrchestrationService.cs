// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;

namespace Signaryx.Core.Services.Orchestrations.SigningCodes
{
    internal interface ISigningCodeOrchestrationService
    {
        ValueTask<DateTimeOffset> SendSigningCodeAsync(
            Participant participant,
            CancellationToken cancellationToken = default);

        ValueTask<SigningCode> ConfirmSigningCodeAsync(
            Guid participantId,
            string code,
            CancellationToken cancellationToken = default);
    }
}
