// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Services.Coordinations.Approvals;

namespace Signaryx.Core.Clients.Approvals
{
    internal partial class ApprovalsClient : IApprovalsClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public ApprovalsClient(IServiceScopeFactory serviceScopeFactory) =>
            this.serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<Document> ApproveDocumentAsync(
            Approval approval,
            PdfStamp stamp,
            Guid stampedDocumentId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.ApproveDocumentAsync(approval, stamp, stampedDocumentId, cancellationToken), cancellationToken);
        }

        // Every call gets its own services and database context, so one client can serve many requests at once.
        private async ValueTask<T> ExecuteAsync<T>(
            Func<IApprovalCoordinationService, ValueTask<T>> operation,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IApprovalCoordinationService approvalCoordinationService =
                    serviceScope.ServiceProvider.GetRequiredService<IApprovalCoordinationService>();

                return await operation(approvalCoordinationService);
            }, cancellationToken);
        }
    }
}
