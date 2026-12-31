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

        public ValueTask<SigningSession> ApproveAndSendDocumentAsync(
            ApprovedSigning approvedSigning,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
