// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Signaryx.Core.Clients;

namespace Signaryx
{
    /// <summary>
    /// Creates the client when the application starts, so that a wrong setting stops it then and not on the
    /// first request.
    /// </summary>
    internal class SignaryxInitializer : IHostedService
    {
        private readonly IServiceProvider serviceProvider;

        public SignaryxInitializer(IServiceProvider serviceProvider) =>
            this.serviceProvider = serviceProvider;

        public Task StartAsync(CancellationToken cancellationToken)
        {
            this.serviceProvider.GetRequiredService<ISignaryxClient>();

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
