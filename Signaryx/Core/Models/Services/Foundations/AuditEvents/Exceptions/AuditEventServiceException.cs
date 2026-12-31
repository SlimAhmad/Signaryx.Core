// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions
{
    internal class AuditEventServiceException : Xeption
    {
        public AuditEventServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
