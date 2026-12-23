// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Signaryx.Avalonia.Brokers.Apis;
using Signaryx.Avalonia.Brokers.Loggings;
using Signaryx.Avalonia.Brokers.Pdfs;
using Signaryx.Avalonia.Models.Configurations;
using Signaryx.Avalonia.Models.Configurations.Exceptions;
using Signaryx.Avalonia.Services.Foundations.DocumentPages;
using Signaryx.Avalonia.Services.Foundations.Signings;
using Signaryx.Avalonia.Services.Orchestrations.SigningViews;

namespace Signaryx.Avalonia.Compositions
{
    // Puts the services together, so that an app only has to give a configuration.
    internal static class SigningComposition
    {
        public static ISigningViewOrchestrationService Compose(SigningConfiguration signingConfiguration)
        {
            ValidateSigningConfiguration(signingConfiguration);
            ILoggerFactory loggerFactory = signingConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;
            var loggingBroker = new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>());
            var signingApiBroker = new SigningApiBroker(signingConfiguration);
            var pdfBroker = new PdfBroker();

            return new SigningViewOrchestrationService(
                signingService: new SigningService(signingApiBroker, loggingBroker),
                documentPageService: new DocumentPageService(pdfBroker, loggingBroker),
                loggingBroker: loggingBroker);
        }

        // The signer token goes to this address, so it must not travel in the clear.
        private static void ValidateSigningConfiguration(SigningConfiguration signingConfiguration)
        {
            if (IsSafe(signingConfiguration.ApiAddress) is false)
            {
                throw new InvalidSigningConfigurationException(
                    message: "Signing API address must start with https.");
            }

            if (string.IsNullOrWhiteSpace(signingConfiguration.SignerToken))
            {
                throw new InvalidSigningConfigurationException(
                    message: "Signer token is required.");
            }
        }

        private static bool IsSafe(Uri address) =>
            address is { IsAbsoluteUri: true }
            && (address.Scheme == Uri.UriSchemeHttps || (address.Scheme == Uri.UriSchemeHttp && address.IsLoopback));
    }
}
