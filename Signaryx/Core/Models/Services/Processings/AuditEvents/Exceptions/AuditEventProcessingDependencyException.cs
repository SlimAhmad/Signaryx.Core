// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.AuditEvents.Exceptions
{
    internal class AuditEventProcessingDependencyException : Xeption
    {
        public AuditEventProcessingDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
