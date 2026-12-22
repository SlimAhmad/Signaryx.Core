// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Services.Foundations.AuditEvents;

namespace Signaryx.Core.Services.Processings.AuditEvents
{
    internal partial class AuditEventProcessingService : IAuditEventProcessingService
    {
        private readonly IAuditEventService auditEventService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public AuditEventProcessingService(
            IAuditEventService auditEventService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.auditEventService = auditEventService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<AuditEvent> RecordAuditEventAsync(
            AuditEvent auditEvent,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
