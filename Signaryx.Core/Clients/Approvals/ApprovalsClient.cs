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
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
