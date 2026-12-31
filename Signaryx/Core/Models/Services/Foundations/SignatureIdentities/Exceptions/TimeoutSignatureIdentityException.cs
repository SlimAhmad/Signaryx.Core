// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions
{
    public class TimeoutSignatureIdentityException : Xeption
    {
        public TimeoutSignatureIdentityException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
