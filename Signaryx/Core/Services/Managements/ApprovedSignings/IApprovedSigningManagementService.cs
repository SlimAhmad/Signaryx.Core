// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings;

namespace Signaryx.Core.Services.Managements.ApprovedSignings
{
    internal interface IApprovedSigningManagementService
    {
        ValueTask<SigningSession> ApproveAndSendDocumentAsync(
            ApprovedSigning approvedSigning,
            CancellationToken cancellationToken = default);
    }
}
