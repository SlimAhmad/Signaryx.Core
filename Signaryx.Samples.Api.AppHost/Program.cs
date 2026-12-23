// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

namespace Signaryx.Samples.Api.AppHost
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

            // The values come from user secrets. The Aspire dashboard asks for any that is missing.
            IResourceBuilder<ParameterResource> apiKey =
                builder.AddParameter(name: "api-key", secret: true);

            IResourceBuilder<ParameterResource> docuSealApiKey =
                builder.AddParameter(name: "docuseal-api-key", secret: true);

            IResourceBuilder<ParameterResource> docuSealWebhookSecret =
                builder.AddParameter(name: "docuseal-webhook-secret", secret: true);

            string docuSealApiAddress =
                builder.Configuration["DocuSeal:ApiAddress"] ?? "https://api.docuseal.com";

            IResourceBuilder<PostgresDatabaseResource> database =
                builder.AddPostgres(name: "postgresql")
                    .AddDatabase(name: "SignaryxDB");

            builder.AddDotnetProject(
                name: "signaryx-samples-api",
                path: "../Signaryx.Samples.Api/Signaryx.Samples.Api.csproj")
                .WithReference(database)
                .WithEnvironment("ApiKeys__Key", apiKey)
                .WithEnvironment("DocuSeal__ApiKey", docuSealApiKey)
                .WithEnvironment("DocuSeal__WebhookSecret", docuSealWebhookSecret)
                .WithEnvironment("DocuSeal__ApiAddress", docuSealApiAddress)
                .WaitFor(database);

            builder.Build().Run();
        }
    }
}
