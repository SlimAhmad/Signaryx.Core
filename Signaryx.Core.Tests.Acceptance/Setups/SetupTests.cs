// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.Setups
{
    [Collection(nameof(ClientTestCollection))]
    public class SetupTests
    {
        private readonly ClientBroker clientBroker;

        public SetupTests(ClientBroker clientBroker) =>
            this.clientBroker = clientBroker;

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldServeSignersWithOneSetupAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            WebApplicationBuilder builder = CreateBuilder();
            SignaryxBuilder signaryxBuilder = builder.Services.AddSignaryx();

            // when
            UseDatabase(signaryxBuilder, databaseName)
                .UseFileSystem(this.clientBroker.RootFolder)
                .AddDocuSeal(this.clientBroker.DocuSealServerBroker.Account)
                .AddEndpoints();

            await using WebApplication webApplication = builder.Build();
            webApplication.UseAuthentication();
            webApplication.UseAuthorization();
            webApplication.MapControllers();
            await webApplication.StartAsync(cancellationToken);
            Document storedDocument = await AddDocumentAsync(webApplication, cancellationToken);

            using var httpClient = new HttpClient();

            using HttpResponseMessage response = await httpClient.GetAsync(
                $"{webApplication.Urls.Single()}/api/signaryx/v1/signings/current", cancellationToken);

            // then
            storedDocument.Hash.Should().NotBeNullOrEmpty();
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ShouldKeepFilesInAzureBlobsAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            var blobContainerClient = new BlobContainerClient(
                this.clientBroker.AzureBlobsConnectionString, blobContainerName: $"setup-{Guid.NewGuid()}");

            await blobContainerClient.CreateAsync(cancellationToken: cancellationToken);
            WebApplicationBuilder builder = CreateBuilder();

            // when
            UseDatabase(builder.Services.AddSignaryx(), ClientBroker.PostgreSql)
                .UseAzureBlobs(blobContainerClient);

            await using WebApplication webApplication = builder.Build();
            Document storedDocument = await AddDocumentAsync(webApplication, cancellationToken);

            bool isStored = await blobContainerClient
                .GetBlobClient($"{storedDocument.TenantId}/{storedDocument.Id}/{storedDocument.Hash}")
                    .ExistsAsync(cancellationToken);

            // then
            isStored.Should().BeTrue();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void ShouldRefuseMissingConnectionString(string invalidConnectionString)
        {
            // given
            SignaryxBuilder signaryxBuilder = new ServiceCollection().AddSignaryx();

            // when
            Action useSqlServerAction = () => signaryxBuilder.UseSqlServer(invalidConnectionString);
            Action usePostgreSqlAction = () => signaryxBuilder.UsePostgreSql(invalidConnectionString);

            // then
            useSqlServerAction.Should().Throw<ArgumentException>();
            usePostgreSqlAction.Should().Throw<ArgumentException>();
        }

        private SignaryxBuilder UseDatabase(SignaryxBuilder signaryxBuilder, string databaseName)
        {
            string connectionString = this.clientBroker.GetConnectionString(databaseName);

            return databaseName is ClientBroker.SqlServer
                ? signaryxBuilder.UseSqlServer(connectionString)
                : signaryxBuilder.UsePostgreSql(connectionString);
        }

        private static WebApplicationBuilder CreateBuilder()
        {
            WebApplicationBuilder builder = WebApplication.CreateSlimBuilder();
            builder.WebHost.UseUrls("http://127.0.0.1:0");
            builder.Logging.ClearProviders();

            return builder;
        }

        private static async ValueTask<Document> AddDocumentAsync(
            WebApplication webApplication,
            CancellationToken cancellationToken)
        {
            Guid documentId = Guid.NewGuid();
            using var content = new MemoryStream(Encoding.UTF8.GetBytes("Offer letter"));

            var document = new Document
            {
                Id = documentId,
                TenantId = Guid.NewGuid(),
                OriginalDocumentId = documentId,
                Version = 1,
                Name = "Offer letter.txt",
                ContentType = "text/plain",
                CreatedDate = DateTimeOffset.UtcNow
            };

            return await webApplication.Services.GetRequiredService<ISignaryxClient>()
                .Documents.AddDocumentAsync(document, content, cancellationToken);
        }
    }
}
