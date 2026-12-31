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
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.SendSigningCodeAsync(signingAction, cancellationToken), cancellationToken);
        }

        public async ValueTask<Participant> ConfirmSigningCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.ConfirmSigningCodeAsync(signingAction, code, cancellationToken), cancellationToken);
        }

        // Every call gets its own services and database context, so one client can serve many requests at once.
        private async ValueTask<T> ExecuteAsync<T>(
            Func<ISigningCodeCoordinationService, ValueTask<T>> operation,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                ISigningCodeCoordinationService signingCodeCoordinationService =
                    serviceScope.ServiceProvider.GetRequiredService<ISigningCodeCoordinationService>();

                return await operation(signingCodeCoordinationService);
            }, cancellationToken);
        }
    }
}
