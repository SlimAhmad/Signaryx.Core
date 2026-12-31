// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.SigningInvitations;
using Signaryx.Core.Services.Managements.SigningInvitations;

namespace Signaryx.Core.Clients.SigningInvitations
{
    internal partial class SigningInvitationsClient : ISigningInvitationsClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public SigningInvitationsClient(IServiceScopeFactory serviceScopeFactory) =>
            this.serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<SigningSession> SendDocumentAsync(
            SigningInvitation signingInvitation,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.SendDocumentAsync(signingInvitation, cancellationToken), cancellationToken);
        }

        // Every call gets its own services and database context, so one client can serve many requests at once.
        private async ValueTask<T> ExecuteAsync<T>(
            Func<ISigningInvitationManagementService, ValueTask<T>> operation,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                ISigningInvitationManagementService signingInvitationManagementService =
                    serviceScope.ServiceProvider.GetRequiredService<ISigningInvitationManagementService>();

                return await operation(signingInvitationManagementService);
            }, cancellationToken);
        }
    }
}
