// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.AuditEvents.Exceptions
{
    public class NullAuditEventProcessingException : Xeption
    {
        public NullAuditEventProcessingException(string message)
            : base(message)
        { }
    }
}
