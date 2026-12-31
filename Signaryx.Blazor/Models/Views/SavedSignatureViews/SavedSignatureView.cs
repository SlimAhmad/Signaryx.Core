// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Blazor.Models.Views.SavedSignatureViews
{
    /// <summary>A person's signature, kept for approving documents.</summary>
    public class SavedSignatureView
    {
        /// <summary>The saved signature, known once it is saved.</summary>
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        /// <summary>The person in your application. Only this person can approve with the signature.</summary>
        public string UserId { get; set; }

        public string Name { get; set; }
        public string Title { get; set; }
        public byte[] Image { get; set; }
    }
}
