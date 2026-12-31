// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Blazor.Models.Views.ApprovalViews.Exceptions
{
    internal class FailedApprovalViewServiceException : Xeption
    {
        public FailedApprovalViewServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
