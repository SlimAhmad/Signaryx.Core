// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions
{
    internal class DocumentOrchestrationDependencyException : Xeption
    {
        public DocumentOrchestrationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
