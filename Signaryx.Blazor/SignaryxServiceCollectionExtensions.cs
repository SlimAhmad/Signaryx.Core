// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Signaryx.Blazor.Brokers.DateTimes;
using Signaryx.Blazor.Brokers.Identifiers;
using Signaryx.Blazor.Brokers.Loggings;
using Signaryx.Blazor.Brokers.Signaryxes;
using Signaryx.Blazor.Services.Views.AgreementViews;
using Signaryx.Blazor.Services.Views.ApprovalViews;
using Signaryx.Blazor.Services.Views.SavedSignatureViews;
using Signaryx.Blazor.Services.Views.SignedDocumentViews;
using Signaryx.Blazor.Services.Views.SigningViews;
using Signaryx.Blazor.Services.Views.TrackingViews;

namespace Signaryx.Blazor
{
    public static class SignaryxServiceCollectionExtensions
    {
        /// <summary>
        /// Registers what the Signaryx components need. Register an ISignaryxClient too. The components run on the
        /// server, so the pages that show them need interactive server rendering.
        /// </summary>
        public static IServiceCollection AddSignaryxComponents(this IServiceCollection services)
        {
            AddBrokers(services);
            AddViewServices(services);

            return services;
        }

        private static void AddBrokers(IServiceCollection services)
        {
            services.AddTransient<ISignaryxBroker, SignaryxBroker>();
            services.AddTransient<IIdentifierBroker, IdentifierBroker>();
            services.AddTransient<IDateTimeBroker, DateTimeBroker>();
            services.AddTransient<ILoggingBroker, LoggingBroker>();
        }

        private static void AddViewServices(IServiceCollection services)
        {
            services.AddTransient<IAgreementViewService, AgreementViewService>();
            services.AddTransient<IApprovalViewService, ApprovalViewService>();
            services.AddTransient<ISavedSignatureViewService, SavedSignatureViewService>();
            services.AddTransient<ISignedDocumentViewService, SignedDocumentViewService>();
            services.AddTransient<ISigningViewService, SigningViewService>();
            services.AddTransient<ITrackingViewService, TrackingViewService>();
        }
    }
}
