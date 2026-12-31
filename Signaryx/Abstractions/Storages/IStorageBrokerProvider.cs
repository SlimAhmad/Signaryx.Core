// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace Signaryx.Abstractions.Storages
{
    public interface IStorageBrokerProvider
    {
        void Configure(DbContextOptionsBuilder optionsBuilder);
        void ConfigureConventions(ModelConfigurationBuilder configurationBuilder);
        void ConfigureModel(ModelBuilder modelBuilder);

        /// <summary>
        /// Translates a native database error to the SQL Server error number with the same meaning,
        /// so that every database reports the same exceptions: 207 for an invalid column,
        /// 208 for an invalid table, 547 for a constraint conflict, 2601 for a duplicate value in a
        /// unique index and 2627 for a duplicate key. Returns 0 for any other error.
        /// </summary>
        int GetSqlErrorCode(DbException dbException);
    }
}
