// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Microsoft.EntityFrameworkCore.Design;
using Signaryx.Core.Brokers.Storages;

namespace Signaryx.SqlServer
{
    internal class SqlServerContextFactory : IDesignTimeDbContextFactory<StorageBroker>
    {
        public StorageBroker CreateDbContext(string[] args)
        {
            string connectionString =
                Environment.GetEnvironmentVariable("CONNECTION_STRING")
                    ?? "Server=(localdb)\\MSSQLLocalDB;Database=SignaryxDB;Trusted_Connection=True";

            return new StorageBroker(new SqlServerStorageBrokerProvider(connectionString));
        }
    }
}
