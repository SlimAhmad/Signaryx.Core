// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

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

            sqlServer.AddDatabase(name: "SqlServerDB", databaseName: "SignaryxDB");
            postgreSql.AddDatabase(name: "PostgreSqlDB", databaseName: "SignaryxDB");

            builder.Build().Run();
        }
    }
}
