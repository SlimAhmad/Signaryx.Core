// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions
{
    public class InvalidAuditEventException : Xeption
    {
        public InvalidAuditEventException(string message)
            : base(message)
        { }
    }
}
