// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.AuditEvents.Exceptions
{
    public class InvalidAuditEventProcessingException : Xeption
    {
        public InvalidAuditEventProcessingException(string message)
            : base(message)
        { }
    }
}
