// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Samples.Blazor.Brokers.DateTimes;
using Signaryx.Samples.Blazor.Brokers.Identifiers;
using Signaryx.Samples.Blazor.Brokers.Loggings;
using Signaryx.Samples.Blazor.Brokers.Messages;
using Signaryx.Samples.Blazor.Brokers.Signaryxs;
using Signaryx.Samples.Blazor.Models.Documents;
using Signaryx.Samples.Blazor.Services.Views.AgreementViews;
using Signaryx.Samples.Blazor.Services.Views.ApprovalViews;
using Signaryx.Samples.Blazor.Services.Views.MessageViews;
using Signaryx.Samples.Blazor.Services.Views.SignedDocumentViews;
using Signaryx.Samples.Blazor.Services.Views.SigningViews;
using Signaryx.Samples.Blazor.Services.Views.TrackingViews;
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
            AddViewServices(builder.Services);
            builder.Services.AddSingleton(LoadSampleDocument(builder.Environment));

            WebApplication webApplication = builder.Build();

            // Connects to the database now, so that a wrong setting stops the sample at once.
            webApplication.Services.GetRequiredService<ISignaryxBroker>();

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
            services.AddSingleton<ISignaryxBroker, SignaryxBroker>();
            services.AddTransient<IDateTimeBroker, DateTimeBroker>();
            services.AddTransient<IIdentifierBroker, IdentifierBroker>();
            services.AddTransient<ILoggingBroker, LoggingBroker>();
        }

        private static void AddViewServices(IServiceCollection services)
        {
            services.AddTransient<IAgreementViewService, AgreementViewService>();
            services.AddTransient<IApprovalViewService, ApprovalViewService>();
            services.AddTransient<IMessageViewService, MessageViewService>();
            services.AddTransient<ISignedDocumentViewService, SignedDocumentViewService>();
            services.AddTransient<ISigningViewService, SigningViewService>();
            services.AddTransient<ITrackingViewService, TrackingViewService>();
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
