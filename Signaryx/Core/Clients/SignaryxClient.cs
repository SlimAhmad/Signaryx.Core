// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Signaryx.Abstractions.Files;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Abstractions.Storages;
using Signaryx.Core.Brokers.Codes;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Files;
using Signaryx.Core.Brokers.Hashes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Pdfs;
using Signaryx.Core.Brokers.SigningCodeSenders;
using Signaryx.Core.Brokers.SigningProviders;
using Signaryx.Core.Brokers.SigningReminderSenders;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Clients.Approvals;
using Signaryx.Core.Clients.ApprovedSignings;
using Signaryx.Core.Clients.Documents;
using Signaryx.Core.Clients.ProviderSignings;
using Signaryx.Core.Clients.SignatureIdentities;
using Signaryx.Core.Clients.SignedDocuments;
using Signaryx.Core.Clients.SigningCodes;
using Signaryx.Core.Clients.SigningInvitations;
using Signaryx.Core.Clients.SigningReminders;
using Signaryx.Core.Clients.SigningSessions;
using Signaryx.Core.Services.Coordinations.Approvals;
using Signaryx.Core.Services.Coordinations.ProviderSignings;
using Signaryx.Core.Services.Coordinations.SigningCodes;
using Signaryx.Core.Services.Coordinations.SigningCompletions;
using Signaryx.Core.Services.Coordinations.SigningRequests;
using Signaryx.Core.Services.Foundations.Approvals;
using Signaryx.Core.Services.Foundations.AuditEvents;
using Signaryx.Core.Services.Foundations.Codes;
using Signaryx.Core.Services.Foundations.Documents;
using Signaryx.Core.Services.Foundations.Files;
using Signaryx.Core.Services.Foundations.Hashes;
using Signaryx.Core.Services.Foundations.Participants;
using Signaryx.Core.Services.Foundations.Pdfs;
using Signaryx.Core.Services.Foundations.ProviderRequests;
using Signaryx.Core.Services.Foundations.SignatureFields;
using Signaryx.Core.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Services.Foundations.SigningCodeMessages;
using Signaryx.Core.Services.Foundations.SigningCodes;
using Signaryx.Core.Services.Foundations.SigningReminders;
using Signaryx.Core.Services.Foundations.SigningRequests;
using Signaryx.Core.Services.Foundations.SigningSessions;
using Signaryx.Core.Services.Managements.ApprovedSignings;
using Signaryx.Core.Services.Managements.SigningInvitations;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Services.Orchestrations.ProviderRequests;
using Signaryx.Core.Services.Orchestrations.SignatureFields;
using Signaryx.Core.Services.Orchestrations.SigningCodes;
using Signaryx.Core.Services.Orchestrations.SigningReminders;
using Signaryx.Core.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Orchestrations.Stampings;
using Signaryx.Core.Services.Processings.AuditEvents;
using Signaryx.Core.Services.Processings.Participants;
using Signaryx.Core.Services.Processings.SignatureIdentities;
using Signaryx.Core.Services.Processings.SigningSessions;

namespace Signaryx.Core.Clients
{
    /// <summary>
    /// The entry point to Signaryx. Create it once and share it: every call gets its own database context.
    /// </summary>
    public class SignaryxClient : ISignaryxClient
    {
        private readonly IStorageBrokerProvider storageBrokerProvider;
        private readonly IFileStorageProvider fileStorageProvider;
        private readonly IPdfEngine pdfEngine;
        private readonly ILoggerFactory loggerFactory;
        private readonly ISigningCodeSender signingCodeSender;
        private readonly ISigningReminderSender signingReminderSender;
        private readonly ISigningProvider signingProvider;

        /// <summary>
        /// Creates the client and brings the database up to date by applying any missing migrations.
        /// </summary>
        /// <param name="storageBrokerProvider">The database, such as Signaryx.SqlServer or Signaryx.PostgreSql.</param>
        /// <param name="fileStorageProvider">Where document files are kept, such as Signaryx.FileSystem.</param>
        /// <param name="pdfEngine">The PDF engine, such as Signaryx.Pdf.</param>
        /// <param name="loggerFactory">Receives the errors Signaryx logs. Nothing is logged without it.</param>
        /// <param name="signingCodeSender">
        /// Delivers one-time codes to signers, by email for example. Only needed to send codes.
        /// </param>
        /// <param name="signingReminderSender">
        /// Delivers reminders to signers, by email for example. Only needed to send reminders.
        /// </param>
        /// <param name="signingProvider">
        /// A signing vendor, such as Signaryx.DocuSeal. Only needed when a vendor collects the signatures.
        /// </param>
        public SignaryxClient(
            IStorageBrokerProvider storageBrokerProvider,
            IFileStorageProvider fileStorageProvider,
            IPdfEngine pdfEngine,
            ILoggerFactory loggerFactory = null,
            ISigningCodeSender signingCodeSender = null,
            ISigningReminderSender signingReminderSender = null,
            ISigningProvider signingProvider = null)
        {
            ArgumentNullException.ThrowIfNull(storageBrokerProvider);
            ArgumentNullException.ThrowIfNull(fileStorageProvider);
            ArgumentNullException.ThrowIfNull(pdfEngine);

            this.storageBrokerProvider = storageBrokerProvider;
            this.fileStorageProvider = fileStorageProvider;
            this.pdfEngine = pdfEngine;
            this.loggerFactory = loggerFactory ?? NullLoggerFactory.Instance;
            this.signingCodeSender = signingCodeSender ?? new MissingSigningCodeSender();
            this.signingReminderSender = signingReminderSender ?? new MissingSigningReminderSender();
            this.signingProvider = signingProvider ?? new MissingSigningProvider();

            MigrateDatabase();
            InitializeClients(ConfigureDependencies());
        }

        public IDocumentsClient Documents { get; private set; }
        public ISignatureIdentitiesClient SignatureIdentities { get; private set; }
        public IApprovalsClient Approvals { get; private set; }
        public IApprovedSigningsClient ApprovedSignings { get; private set; }
        public ISigningInvitationsClient SigningInvitations { get; private set; }
        public ISigningSessionsClient SigningSessions { get; private set; }
        public ISignedDocumentsClient SignedDocuments { get; private set; }
        public ISigningCodesClient SigningCodes { get; private set; }
        public ISigningRemindersClient SigningReminders { get; private set; }
        public IProviderSigningsClient ProviderSignings { get; private set; }

        private void MigrateDatabase()
        {
            using var storageBroker = new StorageBroker(this.storageBrokerProvider);
            storageBroker.Database.Migrate();
        }

        private void InitializeClients(IServiceProvider serviceProvider)
        {
            this.Documents = serviceProvider.GetRequiredService<IDocumentsClient>();
            this.SignatureIdentities = serviceProvider.GetRequiredService<ISignatureIdentitiesClient>();
            this.Approvals = serviceProvider.GetRequiredService<IApprovalsClient>();
            this.ApprovedSignings = serviceProvider.GetRequiredService<IApprovedSigningsClient>();
            this.SigningInvitations = serviceProvider.GetRequiredService<ISigningInvitationsClient>();
            this.SigningSessions = serviceProvider.GetRequiredService<ISigningSessionsClient>();
            this.SignedDocuments = serviceProvider.GetRequiredService<ISignedDocumentsClient>();
            this.SigningCodes = serviceProvider.GetRequiredService<ISigningCodesClient>();
            this.SigningReminders = serviceProvider.GetRequiredService<ISigningRemindersClient>();
            this.ProviderSignings = serviceProvider.GetRequiredService<IProviderSigningsClient>();
        }

        private IServiceProvider ConfigureDependencies()
        {
            var services = new ServiceCollection();
            RegisterBrokers(services);
            RegisterFoundationServices(services);
            RegisterProcessingServices(services);
            RegisterOrchestrationServices(services);
            RegisterCoordinationServices(services);
            RegisterManagementServices(services);
            RegisterClients(services);

            return services.BuildServiceProvider(validateScopes: true);
        }

        private void RegisterBrokers(IServiceCollection services)
        {
            // Registered as an instance, so disposing the container never disposes the application's factory.
            services.AddSingleton(this.loggerFactory);
            services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));
            services.AddTransient<ILoggingBroker, LoggingBroker>();
            services.AddTransient<IDateTimeBroker, DateTimeBroker>();
            services.AddTransient<IHashBroker, HashBroker>();
            services.AddTransient<IFileBroker>(_ => new FileBroker(this.fileStorageProvider));
            services.AddTransient<IPdfEngineBroker>(_ => new PdfEngineBroker(this.pdfEngine));
            services.AddTransient<ICodeBroker, CodeBroker>();

            services.AddTransient<ISigningCodeSenderBroker>(_ =>
                new SigningCodeSenderBroker(this.signingCodeSender));

            services.AddTransient<ISigningReminderSenderBroker>(_ =>
                new SigningReminderSenderBroker(this.signingReminderSender));

            services.AddTransient<ISigningProviderBroker>(_ =>
                new SigningProviderBroker(this.signingProvider));

            services.AddTransient<IStorageBroker>(_ => new StorageBroker(this.storageBrokerProvider));
        }

        private static void RegisterFoundationServices(IServiceCollection services)
        {
            services.AddTransient<IDocumentService, DocumentService>();
            services.AddTransient<IFileService, FileService>();
            services.AddTransient<IHashService, HashService>();
            services.AddTransient<ISignatureFieldService, SignatureFieldService>();
            services.AddTransient<ISignatureIdentityService, SignatureIdentityService>();
            services.AddTransient<IApprovalService, ApprovalService>();
            services.AddTransient<IPdfService, PdfService>();
            services.AddTransient<IAuditEventService, AuditEventService>();
            services.AddTransient<IParticipantService, ParticipantService>();
            services.AddTransient<ISigningSessionService, SigningSessionService>();
            services.AddTransient<ISigningCodeService, SigningCodeService>();
            services.AddTransient<ICodeService, CodeService>();
            services.AddTransient<ISigningCodeMessageService, SigningCodeMessageService>();
            services.AddTransient<ISigningReminderService, SigningReminderService>();
            services.AddTransient<IProviderRequestService, ProviderRequestService>();
            services.AddTransient<ISigningRequestService, SigningRequestService>();
        }

        private static void RegisterProcessingServices(IServiceCollection services)
        {
            services.AddTransient<ISignatureIdentityProcessingService, SignatureIdentityProcessingService>();
            services.AddTransient<IAuditEventProcessingService, AuditEventProcessingService>();
            services.AddTransient<IParticipantProcessingService, ParticipantProcessingService>();
            services.AddTransient<ISigningSessionProcessingService, SigningSessionProcessingService>();
        }

        private static void RegisterOrchestrationServices(IServiceCollection services)
        {
            services.AddTransient<IDocumentOrchestrationService, DocumentOrchestrationService>();
            services.AddTransient<IStampingOrchestrationService, StampingOrchestrationService>();
            services.AddTransient<ISignatureFieldOrchestrationService, SignatureFieldOrchestrationService>();
            services.AddTransient<ISigningSessionOrchestrationService, SigningSessionOrchestrationService>();
            services.AddTransient<ISigningCodeOrchestrationService, SigningCodeOrchestrationService>();
            services.AddTransient<ISigningReminderOrchestrationService, SigningReminderOrchestrationService>();
            services.AddTransient<IProviderRequestOrchestrationService, ProviderRequestOrchestrationService>();
        }

        private static void RegisterCoordinationServices(IServiceCollection services)
        {
            services.AddTransient<IApprovalCoordinationService, ApprovalCoordinationService>();
            services.AddTransient<ISigningRequestCoordinationService, SigningRequestCoordinationService>();
            services.AddTransient<ISigningCompletionCoordinationService, SigningCompletionCoordinationService>();
            services.AddTransient<ISigningCodeCoordinationService, SigningCodeCoordinationService>();
            services.AddTransient<IProviderSigningCoordinationService, ProviderSigningCoordinationService>();
        }

        private static void RegisterManagementServices(IServiceCollection services)
        {
            services.AddTransient<IApprovedSigningManagementService, ApprovedSigningManagementService>();
            services.AddTransient<ISigningInvitationManagementService, SigningInvitationManagementService>();
        }

        private static void RegisterClients(IServiceCollection services)
        {
            services.AddSingleton<IDocumentsClient, DocumentsClient>();
            services.AddSingleton<ISignatureIdentitiesClient, SignatureIdentitiesClient>();
            services.AddSingleton<IApprovalsClient, ApprovalsClient>();
            services.AddSingleton<IApprovedSigningsClient, ApprovedSigningsClient>();
            services.AddSingleton<ISigningInvitationsClient, SigningInvitationsClient>();
            services.AddSingleton<ISigningSessionsClient, SigningSessionsClient>();
            services.AddSingleton<ISignedDocumentsClient, SignedDocumentsClient>();
            services.AddSingleton<ISigningCodesClient, SigningCodesClient>();
            services.AddSingleton<ISigningRemindersClient, SigningRemindersClient>();
            services.AddSingleton<IProviderSigningsClient, ProviderSigningsClient>();
        }
    }
}
