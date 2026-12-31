// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.SigningInvitations;

namespace Signaryx.Core.Clients.SigningInvitations
{
    public interface ISigningInvitationsClient
    {
        /// <summary>
        /// Stores a PDF and opens it for people to sign, through a signing vendor if the invitation names one.
        /// If it fails halfway, repeat the request with the same ids.
        /// </summary>
        ValueTask<SigningSession> SendDocumentAsync(
            SigningInvitation signingInvitation,
            CancellationToken cancellationToken = default);
    }
}
