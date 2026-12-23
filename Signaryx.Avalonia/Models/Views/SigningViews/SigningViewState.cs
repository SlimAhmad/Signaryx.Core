// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Avalonia.Models.Views.SigningViews
{
    /// <summary>What the signer can do now.</summary>
    public enum SigningViewState
    {
        /// <summary>The signing hasn't started, or someone else signs first.</summary>
        Waiting,

        /// <summary>The signer must confirm a one-time code before they sign.</summary>
        ConfirmingCode,

        /// <summary>The signer can sign or decline.</summary>
        Signing,

        /// <summary>The signer signs on the page of a signing vendor.</summary>
        SigningWithProvider,

        /// <summary>This person signed, and others still have to.</summary>
        Signed,

        /// <summary>Everyone signed.</summary>
        Completed,

        /// <summary>Someone declined, so nobody can sign any more.</summary>
        Declined,

        /// <summary>The time to sign has passed.</summary>
        Expired,

        /// <summary>The sender withdrew the document.</summary>
        Cancelled
    }
}
