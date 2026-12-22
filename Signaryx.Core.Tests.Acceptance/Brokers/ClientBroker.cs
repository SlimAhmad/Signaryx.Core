// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Microsoft.EntityFrameworkCore;
using Signaryx.Abstractions.Storages;
using Signaryx.Core.Brokers.Storages;
using Signaryx.PostgreSql;
using Signaryx.SqlServer;

namespace Signaryx.Core.Tests.Acceptance.Brokers
{
    public class ClientBroker : IAsyncLifetime
    {
        public const string SqlServer = "SqlServerDB";
        public const string PostgreSql = "PostgreSqlDB";
        private static readonly TimeSpan startupTimeout = TimeSpan.FromMinutes(5);
        private readonly Dictionary<string, IStorageBrokerProvider> storageBrokerProviders = new();
        private DistributedApplication distributedApplication;

        public async ValueTask InitializeAsync()
        {
            using var cancellationTokenSource = new CancellationTokenSource(startupTimeout);
            CancellationToken cancellationToken = cancellationTokenSource.Token;

            IDistributedApplicationTestingBuilder builder =
                await DistributedApplicationTestingBuilder
                    .CreateAsync<Projects.Signaryx_Core_Tests_AppHost>(cancellationToken);

            this.distributedApplication = await builder.BuildAsync(cancellationToken);
            await this.distributedApplication.StartAsync(cancellationToken);

            this.storageBrokerProviders[SqlServer] =
                new SqlServerStorageBrokerProvider(
                    await GetConnectionStringAsync(SqlServer, cancellationToken));

            this.storageBrokerProviders[PostgreSql] =
                new PostgreSqlStorageBrokerProvider(
                    await GetConnectionStringAsync(PostgreSql, cancellationToken));

            await MigrateAsync(SqlServer, cancellationToken);
            await MigrateAsync(PostgreSql, cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            if (this.distributedApplication is not null)
            {
                await this.distributedApplication.DisposeAsync();
            }
        }

        internal StorageBroker CreateStorageBroker(string databaseName) =>
            new StorageBroker(this.storageBrokerProviders[databaseName]);

        private async ValueTask<string> GetConnectionStringAsync(
            string databaseName,
            CancellationToken cancellationToken)
        {
            await this.distributedApplication.ResourceNotifications
                .WaitForResourceHealthyAsync(databaseName, cancellationToken);

            return await this.distributedApplication.GetConnectionStringAsync(
                databaseName, cancellationToken);
        }

        private async ValueTask MigrateAsync(
            string databaseName,
            CancellationToken cancellationToken)
        {
            await using StorageBroker storageBroker = CreateStorageBroker(databaseName);
            await storageBroker.Database.MigrateAsync(cancellationToken);
        }
    }
}
