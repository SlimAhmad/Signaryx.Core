// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Configuration;
using Signaryx.Abstractions.Pdfs;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.Pdf;

namespace Signaryx.Samples.Blazor.Compositions
{
    /// <summary>Chooses what Signaryx works with, from the settings of the sample.</summary>
    internal static class SignaryxComposition
    {
        public static SignaryxBuilder UseSampleSettings(this SignaryxBuilder builder, IConfiguration configuration)
        {
            IConfigurationSection settings = configuration.GetSection("Signaryx");
            UseDatabase(builder, settings["Database"], configuration.GetConnectionString("Signaryx"));
            UseDocuSeal(builder, settings.GetSection("DocuSeal"));

            return builder.UseFileSystem(Path.GetFullPath(settings["FilesFolder"]))
                .UsePdfEngine(CreatePdfEngine(settings.GetSection("Seal")));
        }

        private static SignaryxBuilder UseDatabase(
            SignaryxBuilder builder,
            string database,
            string connectionString)
        {
            return database switch
            {
                "SqlServer" => builder.UseSqlServer(connectionString),
                "PostgreSql" => builder.UsePostgreSql(connectionString),
                _ => throw new InvalidOperationException("Set Signaryx:Database to PostgreSql or SqlServer.")
            };
        }

        private static void UseDocuSeal(SignaryxBuilder builder, IConfigurationSection settings)
        {
            if (string.IsNullOrWhiteSpace(settings["ApiKey"]) is false)
            {
                builder.AddDocuSeal(
                    new DocuSealAccount
                    {
                        ApiKey = settings["ApiKey"],
                        ApiAddress = settings["ApiAddress"],
                        WebhookSecret = settings["WebhookSecret"]
                    });
            }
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
    }
}
