// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.Approvals;

namespace Signaryx.Core.Services.Foundations.Approvals
{
    internal partial class ApprovalService : IApprovalService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public ApprovalService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Approval> AddApprovalAsync(
            Approval approval,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateApprovalOnAddAsync(approval);

            return await this.storageBroker.InsertApprovalAsync(
                approval, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<Approval>> RetrieveApprovalsByDocumentIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateDocumentId(documentId);

            return await this.storageBroker.SelectApprovalsByDocumentIdAsync(
                documentId, cancellationToken);
        }, cancellationToken);
    }
}
