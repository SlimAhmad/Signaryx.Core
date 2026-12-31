// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Models.Services.Managements.ApprovedSignings
{
    /// <summary>An approval with a saved signature, and the signing session that follows it.</summary>
    public class ApprovedSigning
    {
        /// <summary>Who approves which document, and with which saved signature.</summary>
        public Approval Approval { get; set; }

        /// <summary>Where the saved signature goes. Signaryx takes the image from the saved signature.</summary>
        public PdfStamp Stamp { get; set; }

        /// <summary>
        /// The session in which the other people sign the approved document. Its DocumentId is a new id that the
        /// stamped version gets. Signaryx fills in its DocumentHash.
        /// </summary>
        public SigningSession SigningSession { get; set; }

        public List<Participant> Participants { get; set; }

        /// <summary>The places where the participants sign the stamped version. Can be empty.</summary>
        public List<SignatureField> SignatureFields { get; set; }
    }
}
