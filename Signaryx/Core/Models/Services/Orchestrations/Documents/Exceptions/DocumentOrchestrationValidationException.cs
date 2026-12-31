// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions
{
    internal class DocumentOrchestrationValidationException : Xeption
    {
        public DocumentOrchestrationValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
