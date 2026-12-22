// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Signaryx.Abstractions.Storages;

namespace Signaryx.SqlServer
{
    public sealed class SqlServerStorageBrokerProvider : IStorageBrokerProvider
    {
        private readonly string connectionString;

        public SqlServerStorageBrokerProvider(string connectionString) =>
            this.connectionString = connectionString;

        public void Configure(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                this.connectionString,
                sqlOptions => sqlOptions.MigrationsAssembly("Signaryx.SqlServer"));
        }

        public void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        { }

        public void ConfigureModel(ModelBuilder modelBuilder)
        { }

        public int GetSqlErrorCode(DbException dbException) =>
            (dbException as SqlException)?.Number ?? 0;
    }
}
