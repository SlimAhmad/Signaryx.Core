// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Blazor.Models.Views.AgreementViews
{
    /// <summary>A document on its way to the people who sign it.</summary>
    public class AgreementView
    {
        /// <summary>The signing session, known once the agreement is sent.</summary>
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        /// <summary>The person in your application who sends the agreement. It goes in the audit trail.</summary>
        public string SenderId { get; set; }

        public string DocumentName { get; set; }
        public byte[] Content { get; set; }

        /// <summary>The signing vendor, such as DocuSeal. Null when people sign in this application.</summary>
        public string ProviderName { get; set; }

        public int DaysToSign { get; set; }
        public DateTimeOffset ExpirationDate { get; set; }
        public SigningSessionStatus Status { get; set; }
        public List<SignerView> Signers { get; set; } = [];
    }
}
