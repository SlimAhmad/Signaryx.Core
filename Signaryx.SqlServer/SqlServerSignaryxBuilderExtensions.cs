// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.SqlServer;

namespace Signaryx
{
    public static class SqlServerSignaryxBuilderExtensions
    {
        /// <summary>Keeps the data of Signaryx in this database, whose user must be allowed to change tables.</summary>
        public static SignaryxBuilder UseSqlServer(this SignaryxBuilder builder, string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            return builder.UseStorage(new SqlServerStorageBrokerProvider(connectionString));
        }
    }
}
