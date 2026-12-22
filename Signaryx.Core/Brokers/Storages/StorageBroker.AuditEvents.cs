// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        public DbSet<AuditEvent> AuditEvents { get; set; }

        public async ValueTask<AuditEvent> InsertAuditEventAsync(
            AuditEvent auditEvent,
            CancellationToken cancellationToken = default) =>
            await InsertAsync(auditEvent, cancellationToken);

        public async ValueTask<List<AuditEvent>> SelectAuditEventsBySigningSessionIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await SelectAllAsync<AuditEvent>(
                auditEvent => auditEvent.SigningSessionId == signingSessionId, cancellationToken);
    }
}
