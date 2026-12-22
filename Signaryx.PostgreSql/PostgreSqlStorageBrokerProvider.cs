// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Signaryx.Abstractions.Storages;
using Signaryx.PostgreSql.Converters;

namespace Signaryx.PostgreSql
{
    public sealed class PostgreSqlStorageBrokerProvider : IStorageBrokerProvider
    {
        private readonly string connectionString;

        public PostgreSqlStorageBrokerProvider(string connectionString) =>
            this.connectionString = connectionString;

        public void Configure(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                this.connectionString,
                npgsqlOptions => npgsqlOptions.MigrationsAssembly("Signaryx.PostgreSql"));
        }

        public void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<DateTimeOffset>()
                .HaveConversion<UtcDateTimeOffsetConverter>()
                .HaveColumnType("timestamptz")
                .HavePrecision(6);
        }

        public void ConfigureModel(ModelBuilder modelBuilder)
        { }

        // PostgreSQL has one code for every duplicate. EF names primary keys "PK_...", which tells them apart.
        public int GetSqlErrorCode(DbException dbException) =>
            (dbException as PostgresException) switch
            {
                { SqlState: PostgresErrorCodes.UndefinedColumn } => 207,
                { SqlState: PostgresErrorCodes.UndefinedTable } => 208,
                { SqlState: PostgresErrorCodes.ForeignKeyViolation } => 547,
                { SqlState: PostgresErrorCodes.CheckViolation } => 547,

                {
                    SqlState: PostgresErrorCodes.UniqueViolation,
                    ConstraintName: string constraintName
                } when constraintName.StartsWith("PK_", StringComparison.Ordinal) => 2627,

                { SqlState: PostgresErrorCodes.UniqueViolation } => 2601,
                _ => 0
            };
    }
}
