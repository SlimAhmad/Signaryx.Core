// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using EFxceptions.Brokers.DbErrors;
using EFxceptions.Core;
using EFxceptions.Services;
using Microsoft.EntityFrameworkCore;
using Signaryx.Abstractions.Storages;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker : DbContextBase<DbException>, IDbErrorBroker<DbException>, IStorageBroker
    {
        private readonly IStorageBrokerProvider storageBrokerProvider;

        public StorageBroker(IStorageBrokerProvider storageBrokerProvider) =>
            this.storageBrokerProvider = storageBrokerProvider;

        public int GetSqlErrorCode(DbException exception) =>
            this.storageBrokerProvider.GetSqlErrorCode(exception);

        protected override IDbErrorBroker<DbException> CreateErrorBroker() => this;

        protected override IEFxceptionService CreateEFxceptionService(
            IDbErrorBroker<DbException> errorBroker)
        {
            return new EFxceptionService<DbException>(errorBroker);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            this.storageBrokerProvider.Configure(optionsBuilder);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
            this.storageBrokerProvider.ConfigureConventions(configurationBuilder);

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ConfigureDocuments(modelBuilder.Entity<Document>());
            ConfigureSignatureIdentities(modelBuilder.Entity<SignatureIdentity>());
            ConfigureApprovals(modelBuilder.Entity<Approval>());
            ConfigureSigningSessions(modelBuilder.Entity<SigningSession>());
            ConfigureParticipants(modelBuilder.Entity<Participant>());
            ConfigureAuditEvents(modelBuilder.Entity<AuditEvent>());
            ConfigureSignatureFields(modelBuilder.Entity<SignatureField>());
            ConfigureSigningCodes(modelBuilder.Entity<SigningCode>());
            ConfigureProviderRequests(modelBuilder.Entity<ProviderRequest>());

            this.storageBrokerProvider.ConfigureModel(modelBuilder);
        }

        private async ValueTask<List<T>> SelectAllAsync<T>(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
            where T : class =>
            await this.Set<T>().Where(predicate).ToListAsync(cancellationToken);

        private async ValueTask<T> SelectAsync<T>(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
            where T : class =>
            await this.Set<T>().FirstOrDefaultAsync(predicate, cancellationToken);

        private async ValueTask<T> InsertAsync<T>(
            T entity,
            CancellationToken cancellationToken = default)
            where T : class
        {
            this.Entry(entity).State = EntityState.Added;

            // A failed insert must not be retried by the next save on this context.
            try
            {
                await this.SaveChangesAsync(cancellationToken);
            }
            finally
            {
                this.Entry(entity).State = EntityState.Detached;
            }

            return entity;
        }

        private async ValueTask<T> UpdateAsync<T>(
            T entity,
            CancellationToken cancellationToken = default)
            where T : class
        {
            this.Entry(entity).State = EntityState.Modified;

            // A failed update must not be retried by the next save on this context.
            try
            {
                await this.SaveChangesAsync(cancellationToken);
            }
            finally
            {
                this.Entry(entity).State = EntityState.Detached;
            }

            return entity;
        }

        // The row is updated only if its concurrency tokens still hold the values in storageEntity.
        private async ValueTask<T> UpdateAsync<T>(
            T entity,
            T storageEntity,
            CancellationToken cancellationToken = default)
            where T : class
        {
            this.Entry(entity).OriginalValues.SetValues(storageEntity);

            return await UpdateAsync(entity, cancellationToken);
        }
    }
}
