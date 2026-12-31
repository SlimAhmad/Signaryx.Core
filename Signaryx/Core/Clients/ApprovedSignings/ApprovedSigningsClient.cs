// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings;
using Signaryx.Core.Services.Managements.ApprovedSignings;

namespace Signaryx.Core.Clients.ApprovedSignings
{
    internal partial class ApprovedSigningsClient : IApprovedSigningsClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public ApprovedSigningsClient(IServiceScopeFactory serviceScopeFactory) =>
            this.serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<SigningSession> ApproveAndSendDocumentAsync(
            ApprovedSigning approvedSigning,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.ApproveAndSendDocumentAsync(approvedSigning, cancellationToken), cancellationToken);
        }

        // Every call gets its own services and database context, so one client can serve many requests at once.
        private async ValueTask<T> ExecuteAsync<T>(
            Func<IApprovedSigningManagementService, ValueTask<T>> operation,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IApprovedSigningManagementService approvedSigningManagementService =
                    serviceScope.ServiceProvider.GetRequiredService<IApprovedSigningManagementService>();

                return await operation(approvedSigningManagementService);
            }, cancellationToken);
        }
    }
}
