// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;

namespace Signaryx.Core.Services.Processings.AuditEvents
{
    internal interface IAuditEventProcessingService
    {
        ValueTask<AuditEvent> RecordAuditEventAsync(
            AuditEvent auditEvent,
            CancellationToken cancellationToken = default);

        ValueTask<List<AuditEvent>> RetrieveAuditTrailAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);
    }
}
