// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Blazor.Models.Views.SignedDocumentViews.Exceptions
{
    internal class FailedSignedDocumentViewServiceException : Xeption
    {
        public FailedSignedDocumentViewServiceException(
            string message,
            Exception innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
