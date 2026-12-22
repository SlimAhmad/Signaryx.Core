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
                builder.AddSqlServer(name: "sql");

            sqlServer.AddDatabase(name: "SignaryxDB");

            builder.Build().Run();
        }
    }
}
