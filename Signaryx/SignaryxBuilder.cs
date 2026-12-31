// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Signaryx.Abstractions.Files;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Abstractions.Storages;
using Signaryx.DocuSeal;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.FileSystem;
using Signaryx.Pdf;

namespace Signaryx
{
    /// <summary>
    /// Chooses what Signaryx works with. The packages for databases, Azure and ASP.NET Core add methods of their own.
    /// Choosing the same thing twice keeps the last choice.
    /// </summary>
    public class SignaryxBuilder
    {
        internal SignaryxBuilder(IServiceCollection services) =>
            Services = services;

        public IServiceCollection Services { get; }

        /// <summary>Keeps the data in a database of your own provider.</summary>
        public SignaryxBuilder UseStorage(IStorageBrokerProvider storageBrokerProvider) =>
            Use(storageBrokerProvider);

        /// <summary>Keeps the document files in a folder of this machine.</summary>
        public SignaryxBuilder UseFileSystem(string rootPath) =>
            UseFileStorage(new FileSystemStorageProvider(rootPath));

        /// <summary>Keeps the document files in a storage of your own.</summary>
        public SignaryxBuilder UseFileStorage(IFileStorageProvider fileStorageProvider) =>
            Use(fileStorageProvider);

        /// <summary>Seals every signed PDF with your certificate.</summary>
        public SignaryxBuilder UsePdfSeal(PdfSealOptions sealOptions, PdfCheckOptions checkOptions = null) =>
            UsePdfEngine(new PdfEngine(sealOptions, checkOptions));

        /// <summary>Replaces the default PDF engine.</summary>
        public SignaryxBuilder UsePdfEngine(IPdfEngine pdfEngine) =>
            Use(pdfEngine);

        /// <summary>Lets DocuSeal collect signatures, with one account for the whole application.</summary>
        public SignaryxBuilder AddDocuSeal(DocuSealAccount docuSealAccount) =>
            UseSigningProvider(new DocuSealProvider(docuSealAccount));

        /// <summary>Lets DocuSeal collect signatures, and asks for the account of a tenant when it needs one.</summary>
        public SignaryxBuilder AddDocuSeal(
            Func<Guid, CancellationToken, ValueTask<DocuSealAccount>> retrieveAccountAsync)
        {
            return UseSigningProvider(new DocuSealProvider(retrieveAccountAsync));
        }

        /// <summary>Lets another signing vendor collect signatures.</summary>
        public SignaryxBuilder UseSigningProvider(ISigningProvider signingProvider) =>
            Use(signingProvider);

        /// <summary>Delivers one-time codes. One sender serves the whole application, so it is a singleton.</summary>
        public SignaryxBuilder UseSigningCodeSender<TSender>()
            where TSender : class, ISigningCodeSender
        {
            Services.RemoveAll<ISigningCodeSender>();
            Services.AddSingleton<ISigningCodeSender, TSender>();

            return this;
        }

        /// <summary>Delivers reminders. One sender serves the whole application, so it is a singleton.</summary>
        public SignaryxBuilder UseSigningReminderSender<TSender>()
            where TSender : class, ISigningReminderSender
        {
            Services.RemoveAll<ISigningReminderSender>();
            Services.AddSingleton<ISigningReminderSender, TSender>();

            return this;
        }

        private SignaryxBuilder Use<T>(T implementation) where T : class
        {
            ArgumentNullException.ThrowIfNull(implementation);
            Services.RemoveAll<T>();
            Services.AddSingleton(implementation);

            return this;
        }
    }
}
