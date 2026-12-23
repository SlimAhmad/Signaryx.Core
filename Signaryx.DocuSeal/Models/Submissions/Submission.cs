// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace Signaryx.DocuSeal.Models.Submissions
{
    internal class Submission
    {
        public long Id { get; set; }
        public string Status { get; set; }
        public DateTimeOffset? ArchivedAt { get; set; }
        public List<Submitter> Submitters { get; set; }
    }
}
