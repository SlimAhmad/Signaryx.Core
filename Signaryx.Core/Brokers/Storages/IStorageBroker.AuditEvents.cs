// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial interface IStorageBroker
    {
        ValueTask<AuditEvent> InsertAuditEventAsync(
            AuditEvent auditEvent,
            CancellationToken cancellationToken = default);

        ValueTask<List<AuditEvent>> SelectAuditEventsBySigningSessionIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);
    }
}
