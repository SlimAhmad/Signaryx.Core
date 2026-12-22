// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

namespace Signaryx.Abstractions.Storages
{
    public interface IStorageBrokerProvider
    {
        void Configure(DbContextOptionsBuilder optionsBuilder);
        void ConfigureConventions(ModelConfigurationBuilder configurationBuilder);
        void ConfigureModel(ModelBuilder modelBuilder);
    }
}
