// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Azure.Storage.Blobs;
using Signaryx.Abstractions.Files;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Abstractions.Storages;
using Signaryx.AzureBlobs;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Clients;
using Signaryx.DocuSeal;
using Signaryx.FileSystem;
using Signaryx.Pdf;
using Signaryx.PostgreSql;
using Signaryx.SqlServer;

namespace Signaryx.Core.Tests.Acceptance.Brokers
{
    public class ClientBroker : IAsyncLifetime
    {
        public const string SqlServer = "SqlServerDB";
        public const string PostgreSql = "PostgreSqlDB";
        private const string AzureBlobs = "AzureBlobs";
        private static readonly TimeSpan startupTimeout = TimeSpan.FromMinutes(5);
        private readonly Dictionary<string, string> connectionStrings = new();
        private readonly Dictionary<string, IStorageBrokerProvider> storageBrokerProviders = new();
        private readonly Dictionary<string, ISignaryxClient> clients = new();
        private DistributedApplication distributedApplication;

        public CertificateAuthorityBroker CertificateAuthorityBroker { get; } =
            new CertificateAuthorityBroker();

        public SigningCodeSender SigningCodeSender { get; } =
            new SigningCodeSender();

        public SigningReminderSender SigningReminderSender { get; } =
            new SigningReminderSender();

        public DocuSealServerBroker DocuSealServerBroker { get; } =
            new DocuSealServerBroker();

        public string AzureBlobsConnectionString { get; private set; }

        public string RootFolder { get; } =
            Directory.CreateTempSubdirectory(prefix: "signaryx-").FullName;

        public async ValueTask InitializeAsync()
        {
            using var cancellationTokenSource = new CancellationTokenSource(startupTimeout);
            CancellationToken cancellationToken = cancellationTokenSource.Token;

            IDistributedApplicationTestingBuilder builder =
                await DistributedApplicationTestingBuilder
                    .CreateAsync<Projects.Signaryx_Core_Tests_AppHost>(cancellationToken);

            this.distributedApplication = await builder.BuildAsync(cancellationToken);
            await this.distributedApplication.StartAsync(cancellationToken);

            this.connectionStrings[SqlServer] =
                await GetConnectionStringAsync(SqlServer, cancellationToken);

            this.storageBrokerProviders[SqlServer] =
                new SqlServerStorageBrokerProvider(this.connectionStrings[SqlServer]);

            this.connectionStrings[PostgreSql] =
                await GetConnectionStringAsync(PostgreSql, cancellationToken);

            this.storageBrokerProviders[PostgreSql] =
                new PostgreSqlStorageBrokerProvider(this.connectionStrings[PostgreSql]);

            AzureBlobsConnectionString =
                await GetConnectionStringAsync(AzureBlobs, cancellationToken);

            // The databases are empty here, so creating the clients also creates the tables.
            this.clients[SqlServer] = CreateClient(SqlServer, new PdfEngine());
            this.clients[PostgreSql] = CreateClient(PostgreSql, new PdfEngine());
        }

        public async ValueTask DisposeAsync()
        {
            if (this.distributedApplication is not null)
            {
                await this.distributedApplication.DisposeAsync();
            }

            this.CertificateAuthorityBroker.Dispose();
            this.DocuSealServerBroker.Dispose();
            Directory.Delete(this.RootFolder, recursive: true);
        }

        // One client serves every test, as it would serve every request of an application.
        public ISignaryxClient GetClient(string databaseName) =>
            this.clients[databaseName];

        public string GetConnectionString(string databaseName) =>
            this.connectionStrings[databaseName];

        // Uses the same database and files as the other client, with a certificate to seal PDFs.
        public ISignaryxClient CreateSealingClient(string databaseName, Uri timestampServer = null)
        {
            X509Certificate2 rootCertificate = this.CertificateAuthorityBroker.RootCertificate;

            return CreateClient(
                databaseName,
                new PdfEngine(
                    new PdfSealOptions
                    {
                        Certificate = this.CertificateAuthorityBroker.IssueCertificate("Acme"),
                        IssuerCertificates = [rootCertificate],
                        TimestampServer = timestampServer ?? this.CertificateAuthorityBroker.TimestampServer,
                        TimestampIssuerCertificates = [rootCertificate]
                    },
                    new PdfCheckOptions
                    {
                        TrustedRoots = [rootCertificate],
                        PrivateAddresses = [this.CertificateAuthorityBroker.Address]
                    }));
        }

        // Uses the same database as the other client, and keeps the files in Azure Blob Storage.
        public ISignaryxClient CreateAzureBlobsClient(
            string databaseName,
            BlobContainerClient blobContainerClient)
        {
            return CreateClient(
                databaseName,
                new PdfEngine(),
                this.SigningCodeSender,
                this.SigningReminderSender,
                new DocuSealProvider(this.DocuSealServerBroker.Account),
                new AzureBlobStorageProvider(blobContainerClient));
        }

        public ISignaryxClient CreateClientWithoutSenders(string databaseName)
        {
            return CreateClient(
                databaseName,
                new PdfEngine(),
                signingCodeSender: null,
                signingReminderSender: null,
                signingProvider: null);
        }

        internal StorageBroker CreateStorageBroker(string databaseName) =>
            new StorageBroker(this.storageBrokerProviders[databaseName]);

        private async ValueTask<string> GetConnectionStringAsync(
            string resourceName,
            CancellationToken cancellationToken)
        {
            await this.distributedApplication.ResourceNotifications
                .WaitForResourceHealthyAsync(resourceName, cancellationToken);

            return await this.distributedApplication.GetConnectionStringAsync(
                resourceName, cancellationToken);
        }

        private SignaryxClient CreateClient(string databaseName, IPdfEngine pdfEngine)
        {
            return CreateClient(
                databaseName,
                pdfEngine,
                this.SigningCodeSender,
                this.SigningReminderSender,
                new DocuSealProvider(this.DocuSealServerBroker.Account));
        }

        private SignaryxClient CreateClient(
            string databaseName,
            IPdfEngine pdfEngine,
            ISigningCodeSender signingCodeSender,
            ISigningReminderSender signingReminderSender,
            ISigningProvider signingProvider,
            IFileStorageProvider fileStorageProvider = null)
        {
            return new SignaryxClient(
                storageBrokerProvider: this.storageBrokerProviders[databaseName],
                fileStorageProvider: fileStorageProvider ?? new FileSystemStorageProvider(this.RootFolder),
                pdfEngine: pdfEngine,
                signingCodeSender: signingCodeSender,
                signingReminderSender: signingReminderSender,
                signingProvider: signingProvider);
        }
    }
}
