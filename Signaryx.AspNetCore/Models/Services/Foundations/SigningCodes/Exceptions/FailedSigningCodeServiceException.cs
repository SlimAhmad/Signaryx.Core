// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.AspNetCore.Models.Services.Foundations.SigningCodes.Exceptions
{
    public class FailedSigningCodeServiceException : Xeption
    {
        public FailedSigningCodeServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
