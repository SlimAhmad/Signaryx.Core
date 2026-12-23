// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.AspNetCore.Authentications;
using Signaryx.AspNetCore.Brokers.Loggings;
using Signaryx.AspNetCore.Brokers.Protections;
using Signaryx.AspNetCore.Brokers.Signaryxes;
using Signaryx.AspNetCore.Controllers;
using Signaryx.AspNetCore.Services.Foundations.Documents;
using Signaryx.AspNetCore.Services.Foundations.SignerTokens;
using Signaryx.AspNetCore.Services.Foundations.SigningCodes;
using Signaryx.AspNetCore.Services.Foundations.SigningSessions;
using Signaryx.AspNetCore.Services.Orchestrations.Signings;

namespace Signaryx.AspNetCore
{
    public static class SignaryxServiceCollectionExtensions
    {
        /// <summary>
        /// Registers the endpoints for signers and signing vendors. Register an ISignaryxClient too, and call
        /// MapControllers. Without this call the endpoints refuse every request.
        /// </summary>
        public static IServiceCollection AddSignaryxEndpoints(this IServiceCollection services)
        {
            services.AddControllers().AddApplicationPart(typeof(SigningsController).Assembly);
            services.AddDataProtection();

            services.AddAuthentication()
                .AddScheme<AuthenticationSchemeOptions, SignerAuthenticationHandler>(
                    SignerAuthentication.SchemeName, configureOptions: null);

            // A policy of its own, so the application's default policy and sign-in never apply to signers.
            services.AddAuthorizationBuilder()
                .AddPolicy(SignerAuthentication.PolicyName, policy => policy
                    .AddAuthenticationSchemes(SignerAuthentication.SchemeName)
                    .RequireClaim(ClaimsPrincipalExtensions.ParticipantIdClaim));

            AddBrokers(services);
            AddServices(services);

            return services;
        }

        private static void AddBrokers(IServiceCollection services)
        {
            services.AddTransient<ISignaryxBroker, SignaryxBroker>();
            services.AddTransient<IProtectionBroker, ProtectionBroker>();
            services.AddTransient<ILoggingBroker, LoggingBroker>();
        }

        private static void AddServices(IServiceCollection services)
        {
            services.AddTransient<IDocumentService, DocumentService>();
            services.AddTransient<ISigningSessionService, SigningSessionService>();
            services.AddTransient<ISigningCodeService, SigningCodeService>();
            services.AddTransient<ISignerTokenService, SignerTokenService>();
            services.AddTransient<ISigningOrchestrationService, SigningOrchestrationService>();
        }
    }
}
