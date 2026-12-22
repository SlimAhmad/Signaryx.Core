// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Signaryx.Abstractions.Storages;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Clients;
using Signaryx.FileSystem;
using Signaryx.Pdf;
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
        private readonly Dictionary<string, ISignaryxClient> clients = new();
        private DistributedApplication distributedApplication;

        public string RootFolder { get; } =
            Directory.CreateTempSubdirectory(prefix: "signaryx-").FullName;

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

            // The databases are empty here, so creating the clients also creates the tables.
            this.clients[SqlServer] = CreateClient(SqlServer);
            this.clients[PostgreSql] = CreateClient(PostgreSql);
        }

        public async ValueTask DisposeAsync()
        {
            if (this.distributedApplication is not null)
            {
                await this.distributedApplication.DisposeAsync();
            }

            Directory.Delete(this.RootFolder, recursive: true);
        }

        // One client serves every test, as it would serve every request of an application.
        public ISignaryxClient GetClient(string databaseName) =>
            this.clients[databaseName];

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

        private SignaryxClient CreateClient(string databaseName)
        {
            return new SignaryxClient(
                storageBrokerProvider: this.storageBrokerProviders[databaseName],
                fileStorageProvider: new FileSystemStorageProvider(this.RootFolder),
                pdfEngine: new PdfEngine());
        }
    }
}
