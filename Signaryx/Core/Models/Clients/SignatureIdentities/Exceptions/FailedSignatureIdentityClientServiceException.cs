// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Core.Models.Clients.SignatureIdentities.Exceptions
{
    public class FailedSignatureIdentityClientServiceException : Xeption
    {
        public FailedSignatureIdentityClientServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
