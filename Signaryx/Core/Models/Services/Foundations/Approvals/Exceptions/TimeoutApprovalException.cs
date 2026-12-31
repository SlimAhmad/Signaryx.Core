// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Approvals.Exceptions
{
    public class TimeoutApprovalException : Xeption
    {
        public TimeoutApprovalException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
