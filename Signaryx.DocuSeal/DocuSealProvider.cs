// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.DocuSeal.Models.Exceptions;
using Signaryx.DocuSeal.Models.Submissions;

namespace Signaryx.DocuSeal
{
    public partial class DocuSealProvider : ISigningProvider
    {
        private const string CompletedStatus = "completed";
        private static readonly TimeSpan sendingLimit = TimeSpan.FromSeconds(90);
        private readonly Func<Guid, CancellationToken, ValueTask<DocuSealAccount>> retrieveAccountAsync;

        /// <summary>Uses one DocuSeal account for every tenant.</summary>
        /// <exception cref="InvalidDocuSealAccountException">
        /// The API key is missing or the address is not a secure one.
        /// </exception>
        public DocuSealProvider(DocuSealAccount docuSealAccount)
        {
            ValidateAccount(docuSealAccount);
            this.retrieveAccountAsync = (_, _) => ValueTask.FromResult(docuSealAccount);
        }

        /// <summary>Asks your app for the DocuSeal account of a tenant each time it needs one.</summary>
        public DocuSealProvider(Func<Guid, CancellationToken, ValueTask<DocuSealAccount>> retrieveAccountAsync)
        {
            ArgumentNullException.ThrowIfNull(retrieveAccountAsync);
            this.retrieveAccountAsync = retrieveAccountAsync;
        }

        public string Name => "DocuSeal";

        public ValueTask<string> SendSigningRequestAsync(
            SigningRequest signingRequest,
            Stream content,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<SigningReport> RetrieveSigningReportAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask CancelSigningRequestAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Stream> RetrieveSignedDocumentAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Guid?> ReadSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
