// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Processings.AuditEvents.Exceptions;

namespace Signaryx.Core.Services.Processings.AuditEvents
{
    internal partial class AuditEventProcessingService
    {
        private static void ValidateAuditEventIsNotNull(AuditEvent auditEvent)
        {
            if (auditEvent is null)
            {
                throw new NullAuditEventProcessingException(
                    message: "Audit event is null.");
            }
        }
    }
}
