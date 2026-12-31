// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.SigningInvitations;

namespace Signaryx.Core.Services.Managements.SigningInvitations
{
    internal interface ISigningInvitationManagementService
    {
        ValueTask<SigningSession> SendDocumentAsync(
            SigningInvitation signingInvitation,
            CancellationToken cancellationToken = default);
    }
}
