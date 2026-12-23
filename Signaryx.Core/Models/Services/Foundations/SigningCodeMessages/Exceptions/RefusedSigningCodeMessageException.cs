// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningCodeMessages.Exceptions
{
    public class RefusedSigningCodeMessageException : Xeption
    {
        public RefusedSigningCodeMessageException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
