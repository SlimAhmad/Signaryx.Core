// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Samples.Blazor.Brokers.Messages;
using Signaryx.Samples.Blazor.Brokers.Signaryxes;
using Signaryx.Samples.Blazor.Compositions;
using Signaryx.Samples.Blazor.Models.Documents;
using Signaryx.Samples.Blazor.Services.Views.DocumentViews;
using Signaryx.Samples.Blazor.Services.Views.MessageViews;
using Signaryx.Samples.Blazor.Views;

namespace Signaryx.Samples.Blazor
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            builder.Services.AddRazorComponents().AddInteractiveServerComponents();
            AddBrokers(builder.Services);
            AddSignaryx(builder.Services, builder.Configuration);
            AddViewServices(builder.Services);
            builder.Services.AddSingleton(LoadSampleDocument(builder.Environment));

            WebApplication webApplication = builder.Build();
            webApplication.UseAntiforgery();
            webApplication.MapStaticAssets();
            webApplication.MapRazorComponents<App>().AddInteractiveServerRenderMode();
            webApplication.Run();
        }

        private static void AddBrokers(IServiceCollection services)
        {
            services.AddSingleton<MessageBroker>();
            services.AddSingleton<IMessageBroker>(provider => provider.GetRequiredService<MessageBroker>());
            services.AddSingleton<ISigningCodeSender>(provider => provider.GetRequiredService<MessageBroker>());
            services.AddSingleton<ISigningReminderSender>(provider => provider.GetRequiredService<MessageBroker>());
            services.AddTransient<ISignaryxBroker, SignaryxBroker>();
        }

        private static void AddSignaryx(IServiceCollection services, IConfiguration configuration)
        {
            services.AddSignaryx()
                .UseSampleSettings(configuration)
                .AddComponents();
        }

        private static void AddViewServices(IServiceCollection services)
        {
            services.AddTransient<IDocumentViewService, DocumentViewService>();
            services.AddTransient<IMessageViewService, MessageViewService>();
        }

        private static SampleDocument LoadSampleDocument(IWebHostEnvironment environment)
        {
            return new SampleDocument
            {
                Name = "Offer letter.pdf",
                Content = File.ReadAllBytes(
                    Path.Combine(environment.ContentRootPath, "Samples", "offer-letter.pdf"))
            };
        }
    }
}
