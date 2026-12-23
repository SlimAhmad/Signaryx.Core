// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Samples.Blazor.Models.Views.SigningViews
{
    public class SigningView
    {
        public Guid AgreementId { get; set; }
        public Guid SignerId { get; set; }
        public string SignerEmail { get; set; }
        public byte[] SignatureImage { get; set; }
        public string Code { get; set; }
        public string DeclineReason { get; set; }
    }
}
