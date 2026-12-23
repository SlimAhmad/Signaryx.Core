// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace Signaryx.Abstractions.SigningProviders
{
    public class SigningRequestSigner
    {
        public Guid ParticipantId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        /// <summary>People with the same order can sign at the same time. The lowest order goes first.</summary>
        public int SigningOrder { get; set; }

        public List<SigningRequestField> Fields { get; set; }
    }
}
