// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Signaryx.Abstractions.Files;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Abstractions.Storages;
using Signaryx.Core.Clients;
using Signaryx.Pdf;

namespace Signaryx
{
    public static class SignaryxServiceCollectionExtensions
    {
        /// <summary>
        /// Adds Signaryx. Choose a database and a place for the files on the builder this returns, then inject
        /// <see cref="ISignaryxClient" />. The database is created or updated when the application starts.
        /// </summary>
        public static SignaryxBuilder AddSignaryx(this IServiceCollection services)
        {
            services.TryAddSingleton<IPdfEngine>(_ => new PdfEngine());
            services.TryAddSingleton<ISignaryxClient>(CreateClient);
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, SignaryxInitializer>());

            return new SignaryxBuilder(services);
        }

        private static SignaryxClient CreateClient(IServiceProvider serviceProvider)
        {
            return new SignaryxClient(
                storageBrokerProvider: serviceProvider.GetService<IStorageBrokerProvider>()
                    ?? throw new InvalidOperationException(
                        "Signaryx has no database. Call UseSqlServer or UsePostgreSql after AddSignaryx."),

                fileStorageProvider: serviceProvider.GetService<IFileStorageProvider>()
                    ?? throw new InvalidOperationException(
                        "Signaryx has no place for files. Call UseFileSystem or UseAzureBlobs after AddSignaryx."),

                pdfEngine: serviceProvider.GetRequiredService<IPdfEngine>(),
                loggerFactory: serviceProvider.GetService<ILoggerFactory>(),
                signingCodeSender: serviceProvider.GetService<ISigningCodeSender>(),
                signingReminderSender: serviceProvider.GetService<ISigningReminderSender>(),
                signingProvider: serviceProvider.GetService<ISigningProvider>());
        }
    }
}
