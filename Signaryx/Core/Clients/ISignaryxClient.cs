// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Clients.Approvals;
using Signaryx.Core.Clients.ApprovedSignings;
using Signaryx.Core.Clients.Documents;
using Signaryx.Core.Clients.ProviderSignings;
using Signaryx.Core.Clients.SignatureIdentities;
using Signaryx.Core.Clients.SignedDocuments;
using Signaryx.Core.Clients.SigningCodes;
using Signaryx.Core.Clients.SigningInvitations;
using Signaryx.Core.Clients.SigningReminders;
using Signaryx.Core.Clients.SigningSessions;

namespace Signaryx.Core.Clients
{
    public interface ISignaryxClient
    {
        /// <summary>Sends a PDF to its signers in one call.</summary>
        ISigningInvitationsClient SigningInvitations { get; }

        /// <summary>Stores and opens documents.</summary>
        IDocumentsClient Documents { get; }

        /// <summary>Adds and revokes saved signatures.</summary>
        ISignatureIdentitiesClient SignatureIdentities { get; }

        /// <summary>Approves a document with a saved signature.</summary>
        IApprovalsClient Approvals { get; }

        /// <summary>Approves a document with a saved signature and sends it to the other people to sign.</summary>
        IApprovedSigningsClient ApprovedSignings { get; }

        /// <summary>Runs signing sessions: who signs, in what order, and the audit trail.</summary>
        ISigningSessionsClient SigningSessions { get; }

        /// <summary>Signed documents of completed signing sessions.</summary>
        ISignedDocumentsClient SignedDocuments { get; }

        /// <summary>Sends one-time codes to signers and checks them.</summary>
        ISigningCodesClient SigningCodes { get; }

        /// <summary>Reminds signers that it is their turn.</summary>
        ISigningRemindersClient SigningReminders { get; }

        /// <summary>Lets a signing vendor, such as DocuSeal, collect the signatures of a session.</summary>
        IProviderSigningsClient ProviderSignings { get; }
    }
}
