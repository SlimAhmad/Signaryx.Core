// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SignedDocuments.Exceptions
{
    public class SignedDocumentClientServiceException : Xeption
    {
        public SignedDocumentClientServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
