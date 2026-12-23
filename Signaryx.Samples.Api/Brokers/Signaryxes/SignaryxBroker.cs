// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Signaryx.Core.Clients;
using Signaryx.DocuSeal;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.FileSystem;
using Signaryx.Pdf;
using Signaryx.PostgreSql;

namespace Signaryx.Samples.Api.Brokers.Signaryxes
{
    /// <summary>Holds the one Signaryx client that serves every request.</summary>
    public partial class SignaryxBroker : ISignaryxBroker
    {
        private readonly ISignaryxClient signaryxClient;

        public SignaryxBroker(IConfiguration configuration, ILoggerFactory loggerFactory)
        {
            this.signaryxClient = new SignaryxClient(
                storageBrokerProvider: new PostgreSqlStorageBrokerProvider(
                    configuration.GetConnectionString("SignaryxDB")),

                fileStorageProvider: new FileSystemStorageProvider(
                    configuration["FilesFolder"] ?? Path.Combine(Path.GetTempPath(), "signaryx-samples-api")),

                pdfEngine: new PdfEngine(),
                loggerFactory: loggerFactory,

                signingProvider: new DocuSealProvider(
                    configuration.GetSection("DocuSeal").Get<DocuSealAccount>()));
        }
    }
}
