// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Samples.Api.Models.Services.Foundations.Documents.Exceptions
{
    public class FailedDocumentServiceException : Xeption
    {
        public FailedDocumentServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
