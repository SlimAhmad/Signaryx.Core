// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Services.Orchestrations.SigningReminders;

namespace Signaryx.Core.Clients.SigningReminders
{
    internal partial class SigningRemindersClient : ISigningRemindersClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public SigningRemindersClient(IServiceScopeFactory serviceScopeFactory) =>
            this.serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<List<Participant>> RemindSignersAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
