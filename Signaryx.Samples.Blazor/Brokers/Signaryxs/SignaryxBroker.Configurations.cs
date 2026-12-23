// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Abstractions.Storages;
using Signaryx.Core.Clients;
using Signaryx.DocuSeal;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.FileSystem;
using Signaryx.Pdf;
using Signaryx.Pdf.Models.Checks;
using Signaryx.Pdf.Models.Seals;
using Signaryx.PostgreSql;
using Signaryx.SqlServer;

namespace Signaryx.Samples.Blazor.Brokers.Signaryxs
{
    public partial class SignaryxBroker
    {
        public SignaryxBroker(
            IConfiguration configuration,
            ISigningCodeSender signingCodeSender,
            ISigningReminderSender signingReminderSender,
            ILoggerFactory loggerFactory)
        {
            IConfigurationSection settings = configuration.GetSection("Signaryx");

            this.signaryxClient = new SignaryxClient(
                storageBrokerProvider: CreateStorageBrokerProvider(
                    settings["Database"], configuration.GetConnectionString("Signaryx")),
                fileStorageProvider: new FileSystemStorageProvider(
                    rootPath: Path.GetFullPath(settings["FilesFolder"])),
                pdfEngine: CreatePdfEngine(settings.GetSection("Seal")),
                loggerFactory: loggerFactory,
                signingCodeSender: signingCodeSender,
                signingReminderSender: signingReminderSender,
                signingProvider: CreateSigningProvider(settings.GetSection("DocuSeal")));
        }

        private static IStorageBrokerProvider CreateStorageBrokerProvider(
            string database,
            string connectionString)
        {
            return database switch
            {
                "SqlServer" => new SqlServerStorageBrokerProvider(connectionString),
                "PostgreSql" => new PostgreSqlStorageBrokerProvider(connectionString),
                _ => throw new InvalidOperationException("Set Signaryx:Database to PostgreSql or SqlServer.")
            };
        }

        private static PdfEngine CreatePdfEngine(IConfigurationSection settings)
        {
            return string.IsNullOrWhiteSpace(settings["CertificatePath"])
                ? CreatePdfEngineWithSampleCertificate()
                : CreatePdfEngineWithOwnCertificate(settings);
        }

        // Certificate, key and issuer are PEM files. Keep the key in a vault in a real application.
        private static PdfEngine CreatePdfEngineWithOwnCertificate(IConfigurationSection settings)
        {
            X509Certificate2 issuer = X509CertificateLoader.LoadCertificateFromFile(settings["IssuerPath"]);

            Uri[] privateAddresses = string.IsNullOrWhiteSpace(settings["PrivateAddress"])
                ? []
                : [new Uri(settings["PrivateAddress"])];

            return new PdfEngine(
                new PdfSealOptions
                {
                    Certificate = X509Certificate2.CreateFromPemFile(settings["CertificatePath"]),
                    IssuerCertificates = [issuer],
                    TimestampServer = new Uri(settings["TimestampServer"]),
                    TimestampIssuerCertificates = [issuer]
                },
                new PdfCheckOptions
                {
                    TrustedRoots = [issuer],
                    PrivateAddresses = privateAddresses
                });
        }

        // Made anew each time the sample starts, and trusted only here. Never use one like it for real documents.
        private static PdfEngine CreatePdfEngineWithSampleCertificate()
        {
            using var key = RSA.Create(keySizeInBits: 2048);

            var request = new CertificateRequest(
                "CN=Signaryx Sample Seal", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

            request.CertificateExtensions.Add(
                new X509KeyUsageExtension(
                    X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.NonRepudiation,
                    critical: true));

            X509Certificate2 certificate = request.CreateSelfSigned(
                notBefore: DateTimeOffset.UtcNow.AddDays(-1),
                notAfter: DateTimeOffset.UtcNow.AddYears(1));

            return new PdfEngine(
                new PdfSealOptions
                {
                    Certificate = certificate,
                    Level = PdfSealLevel.Basic
                },
                new PdfCheckOptions
                {
                    TrustedRoots = [certificate],
                    ChecksRevocation = false
                });
        }

        private static ISigningProvider CreateSigningProvider(IConfigurationSection settings)
        {
            if (string.IsNullOrWhiteSpace(settings["ApiKey"]))
            {
                return null;
            }

            return new DocuSealProvider(
                new DocuSealAccount
                {
                    ApiKey = settings["ApiKey"],
                    ApiAddress = settings["ApiAddress"],
                    WebhookSecret = settings["WebhookSecret"]
                });
        }
    }
}
