// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions
{
    public class InvalidDocumentOrchestrationException : Xeption
    {
        public InvalidDocumentOrchestrationException(string message)
            : base(message)
        { }
    }
}
