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
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.RemindSignersAsync(tenantId, signingSessionId, cancellationToken), cancellationToken);
        }

        // Every call gets its own services and database context, so one client can serve many requests at once.
        private async ValueTask<T> ExecuteAsync<T>(
            Func<ISigningReminderOrchestrationService, ValueTask<T>> operation,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                ISigningReminderOrchestrationService signingReminderOrchestrationService =
                    serviceScope.ServiceProvider.GetRequiredService<ISigningReminderOrchestrationService>();

                return await operation(signingReminderOrchestrationService);
            }, cancellationToken);
        }
    }
}
