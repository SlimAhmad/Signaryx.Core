// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;

namespace Signaryx.Core.Models.Services.Managements.SigningInvitations
{
    /// <summary>A PDF, and the people who are asked to sign it.</summary>
    public class SigningInvitation
    {
        /// <summary>
        /// The id that the signing session gets. To repeat an invitation that failed halfway, send the same
        /// object again, or one with the same ids and details.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid TenantId { get; set; }

        /// <summary>The id that the document gets.</summary>
        public Guid DocumentId { get; set; } = Guid.NewGuid();

        public string DocumentName { get; set; }

        /// <summary>The PDF. The stream must be seekable, and is read from its start.</summary>
        public Stream Content { get; set; }

        /// <summary>Who sends the document, such as a user id. It is kept in the audit trail.</summary>
        public string SentBy { get; set; }

        /// <summary>When signing closes. Null when it stays open.</summary>
        public DateTimeOffset? ExpirationDate { get; set; }

        /// <summary>
        /// The signing vendor that collects the signatures, such as DocuSeal. Null when people sign in Signaryx.
        /// </summary>
        public string ProviderName { get; set; }

        public List<InvitedSigner> Signers { get; set; } = [];
    }
}
