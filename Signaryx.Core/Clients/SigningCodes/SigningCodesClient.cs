// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Coordinations.SigningCodes;

namespace Signaryx.Core.Clients.SigningCodes
{
    internal partial class SigningCodesClient : ISigningCodesClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public SigningCodesClient(IServiceScopeFactory serviceScopeFactory) =>
            this.serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<DateTimeOffset> SendSigningCodeAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public async ValueTask<Participant> ConfirmSigningCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
