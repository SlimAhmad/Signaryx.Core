// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Clients.Approvals;
using Signaryx.Core.Clients.Documents;
using Signaryx.Core.Clients.SignatureIdentities;

namespace Signaryx.Core.Clients
{
    public interface ISignaryxClient
    {
        /// <summary>Stores and opens documents.</summary>
        IDocumentsClient Documents { get; }

        /// <summary>Adds and revokes saved signatures.</summary>
        ISignatureIdentitiesClient SignatureIdentities { get; }

        /// <summary>Approves a document with a saved signature.</summary>
        IApprovalsClient Approvals { get; }
    }
}
