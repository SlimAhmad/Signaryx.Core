// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Aspire.Hosting;
using Aspire.Hosting.Testing;

namespace Signaryx.Core.Tests.Acceptance.Brokers
{
    public class ClientBroker : IAsyncLifetime
    {
        private const string DatabaseName = "SignaryxDB";
        private static readonly TimeSpan startupTimeout = TimeSpan.FromMinutes(5);
        private DistributedApplication distributedApplication;

        public string ConnectionString { get; private set; }

        public async ValueTask InitializeAsync()
        {
            using var cancellationTokenSource = new CancellationTokenSource(startupTimeout);
            CancellationToken cancellationToken = cancellationTokenSource.Token;

            IDistributedApplicationTestingBuilder builder =
                await DistributedApplicationTestingBuilder
                    .CreateAsync<Projects.Signaryx_Core_Tests_AppHost>(cancellationToken);

            this.distributedApplication = await builder.BuildAsync(cancellationToken);
            await this.distributedApplication.StartAsync(cancellationToken);

            await this.distributedApplication.ResourceNotifications
                .WaitForResourceHealthyAsync(DatabaseName, cancellationToken);

            this.ConnectionString =
                await this.distributedApplication.GetConnectionStringAsync(
                    DatabaseName, cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            if (this.distributedApplication is not null)
            {
                await this.distributedApplication.DisposeAsync();
            }
        }
    }
}
