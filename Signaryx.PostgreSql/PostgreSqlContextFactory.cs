// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Microsoft.EntityFrameworkCore.Design;
using Signaryx.Core.Brokers.Storages;

namespace Signaryx.PostgreSql
{
    internal class PostgreSqlContextFactory : IDesignTimeDbContextFactory<StorageBroker>
    {
        public StorageBroker CreateDbContext(string[] args)
        {
            string connectionString =
                Environment.GetEnvironmentVariable("CONNECTION_STRING")
                    ?? "Host=localhost;Port=5432;Database=SignaryxDB;Username=postgres;Password=postgres";

            return new StorageBroker(new PostgreSqlStorageBrokerProvider(connectionString));
        }
    }
}
