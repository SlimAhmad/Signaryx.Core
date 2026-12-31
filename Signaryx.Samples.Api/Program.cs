// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.Samples.Api.Authentications;
using Signaryx.Samples.Api.Brokers.DateTimes;
using Signaryx.Samples.Api.Brokers.Identifiers;
using Signaryx.Samples.Api.Brokers.Loggings;
using Signaryx.Samples.Api.Brokers.Signaryxes;
using Signaryx.Samples.Api.Models.Configurations;
using Signaryx.Samples.Api.Services.Foundations.Documents;
using Signaryx.Samples.Api.Services.Foundations.SigningSessions;
using Signaryx.Samples.Api.Services.Orchestrations.Signings;

namespace Signaryx.Samples.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            AddControllers(builder);
            AddSignaryx(builder);
            AddBrokers(builder.Services);
            AddServices(builder.Services);
            WebApplication application = builder.Build();
            application.UseAuthentication();
            application.UseAuthorization();
            application.MapControllers();
            application.Run();
        }

        private static void AddControllers(WebApplicationBuilder builder)
        {
            builder.Services.AddControllers().AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

            builder.Services.AddSingleton(
                builder.Configuration.GetSection("ApiKeys").Get<ApiKeyConfiguration>() ?? new ApiKeyConfiguration());

            builder.Services.AddAuthentication(ApiKeyAuthenticationHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
                    ApiKeyAuthenticationHandler.SchemeName, configureOptions: null);

            builder.Services.AddAuthorization();
        }

        private static void AddSignaryx(WebApplicationBuilder builder)
        {
            string filesFolder = builder.Configuration["FilesFolder"]
                ?? Path.Combine(Path.GetTempPath(), "signaryx-samples-api");

            builder.Services.AddSignaryx()
                .UsePostgreSql(builder.Configuration.GetConnectionString("SignaryxDB"))
                .UseFileSystem(filesFolder)
                .AddDocuSeal(builder.Configuration.GetSection("DocuSeal").Get<DocuSealAccount>());
        }

        private static void AddBrokers(IServiceCollection services)
        {
            services.AddTransient<ISignaryxBroker, SignaryxBroker>();
            services.AddTransient<IDateTimeBroker, DateTimeBroker>();
            services.AddTransient<IIdentifierBroker, IdentifierBroker>();
            services.AddTransient<ILoggingBroker, LoggingBroker>();
        }

        private static void AddServices(IServiceCollection services)
        {
            services.AddTransient<IDocumentService, DocumentService>();
            services.AddTransient<ISigningSessionService, SigningSessionService>();
            services.AddTransient<ISigningOrchestrationService, SigningOrchestrationService>();
        }
    }
}
