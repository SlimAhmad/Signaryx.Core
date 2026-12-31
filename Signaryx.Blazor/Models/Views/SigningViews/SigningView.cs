// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace Signaryx.Blazor.Models.Views.SigningViews
{
    /// <summary>What the signing screen shows.</summary>
    public class SigningView
    {
        public string DocumentName { get; set; }
        public string SignerName { get; set; }
        public string SignerEmail { get; set; }

        /// <summary>The signing vendor that collects the signature. Null when the person signs in this app.</summary>
        public string ProviderName { get; set; }

        public DateTimeOffset? ExpirationDate { get; set; }

        /// <summary>Whether the person must confirm a one-time code. A confirmed code works for a while only.</summary>
        public bool RequiresCode { get; set; }

        /// <summary>Whether the document can be read now.</summary>
        public bool HasDocument { get; set; }

        public SigningViewState State { get; set; }

        /// <summary>Where the person's signature goes. Empty when no place was chosen.</summary>
        public List<SigningFieldView> Fields { get; set; } = [];
    }
}
