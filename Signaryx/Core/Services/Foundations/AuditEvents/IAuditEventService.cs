// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;

namespace Signaryx.Core.Services.Foundations.AuditEvents
{
    internal interface IAuditEventService
    {
        ValueTask<AuditEvent> AddAuditEventAsync(
            AuditEvent auditEvent,
            CancellationToken cancellationToken = default);

        ValueTask<List<AuditEvent>> RetrieveAuditEventsBySigningSessionIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);
    }
}
