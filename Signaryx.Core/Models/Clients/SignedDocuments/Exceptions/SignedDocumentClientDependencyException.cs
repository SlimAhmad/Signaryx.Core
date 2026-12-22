// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SignedDocuments.Exceptions
{
    public class SignedDocumentClientDependencyException : Xeption
    {
        public SignedDocumentClientDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
