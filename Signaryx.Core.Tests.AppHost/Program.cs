// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Azure;

namespace Signaryx.Core.Tests.AppHost
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IDistributedApplicationBuilder builder =
                DistributedApplication.CreateBuilder(args);

            IResourceBuilder<SqlServerServerResource> sqlServer =
                builder.AddSqlServer(name: "sqlserver");

            IResourceBuilder<PostgresServerResource> postgreSql =
                builder.AddPostgres(name: "postgresql");

            // Azurite, Microsoft's emulator of Azure Storage.
            IResourceBuilder<AzureStorageResource> azureStorage =
                builder.AddAzureStorage(name: "azurestorage")
                    .RunAsEmulator();

            sqlServer.AddDatabase(name: "SqlServerDB", databaseName: "SignaryxDB");
            postgreSql.AddDatabase(name: "PostgreSqlDB", databaseName: "SignaryxDB");

            azureStorage.AddBlobs(name: "AzureBlobs");

            builder.Build().Run();
        }
    }
}
