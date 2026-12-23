// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Signaryx.Core.Tests.Acceptance.Brokers;
using Signaryx.Samples.Api.Authentications;

namespace Signaryx.Samples.Api.Tests.Acceptance.Brokers
{
    /// <summary>Starts the sample as its AppHost does, with a stand-in for DocuSeal.</summary>
    public partial class ApiBroker : IAsyncLifetime
    {
        private const string ApiName = "signaryx-samples-api";
        private const string ApiKey = "test-key";
        private static readonly TimeSpan startupTimeout = TimeSpan.FromMinutes(5);
        private DistributedApplication distributedApplication;

        public Guid TenantId { get; } = Guid.Parse("6f0a3c52-5a0c-4b8e-9d0e-2f3b7c1d4e5f");
        public DocuSealServerBroker DocuSealServerBroker { get; } = new DocuSealServerBroker();
        public HttpClient Client { get; private set; }
        public HttpClient AnonymousClient { get; private set; }

        public async ValueTask InitializeAsync()
        {
            using var cancellationTokenSource = new CancellationTokenSource(startupTimeout);
            CancellationToken cancellationToken = cancellationTokenSource.Token;

            IDistributedApplicationTestingBuilder builder =
                await DistributedApplicationTestingBuilder.CreateAsync<Projects.Signaryx_Samples_Api_AppHost>(
                [
                    $"--Parameters:api-key={ApiKey}",
                    $"--Parameters:docuseal-api-key={DocuSealServerBroker.Account.ApiKey}",
                    $"--Parameters:docuseal-webhook-secret={DocuSealServerBroker.Account.WebhookSecret}",
                    $"--DocuSeal:ApiAddress={DocuSealServerBroker.Account.ApiAddress}"
                ],
                cancellationToken);

            this.distributedApplication = await builder.BuildAsync(cancellationToken);
            await this.distributedApplication.StartAsync(cancellationToken);
            AnonymousClient = this.distributedApplication.CreateHttpClient(ApiName);
            Client = this.distributedApplication.CreateHttpClient(ApiName);
            Client.DefaultRequestHeaders.Add(ApiKeyAuthenticationHandler.HeaderName, ApiKey);
            await WaitForApiAsync(cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            if (this.distributedApplication is not null)
            {
                await this.distributedApplication.DisposeAsync();
            }

            DocuSealServerBroker.Dispose();
        }

        // The API answers only after it has created the tables.
        private async ValueTask WaitForApiAsync(CancellationToken cancellationToken)
        {
            while (true)
            {
                try
                {
                    using HttpResponseMessage response =
                        await AnonymousClient.GetAsync("api/home", cancellationToken);

                    if (response.IsSuccessStatusCode)
                    {
                        return;
                    }
                }
                catch (HttpRequestException)
                {
                    // It is still starting.
                }

                await Task.Delay(TimeSpan.FromMilliseconds(500), cancellationToken);
            }
        }
    }
}
