// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.Documents.Exceptions
{
    public class DocumentClientDependencyException : Xeption
    {
        public DocumentClientDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
