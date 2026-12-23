// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Samples.Blazor.Brokers.Loggings;
using Signaryx.Samples.Blazor.Brokers.Signaryxs;
using Signaryx.Samples.Blazor.Models.Tenants;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.SignedDocumentViews;

namespace Signaryx.Samples.Blazor.Services.Views.SignedDocumentViews
{
    public partial class SignedDocumentViewService : ISignedDocumentViewService
    {
        private readonly ISignaryxBroker signaryxBroker;
        private readonly ILoggingBroker loggingBroker;

        public SignedDocumentViewService(
            ISignaryxBroker signaryxBroker,
            ILoggingBroker loggingBroker)
        {
            this.signaryxBroker = signaryxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SignedDocumentView> CreateSignedDocumentViewAsync(
            AgreementView agreementView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateAgreementView(agreementView);

            Document signedDocument = agreementView.ProviderName is null
                ? await this.signaryxBroker.CreateSignedDocumentAsync(
                    SampleTenant.Id, agreementView.Id, cancellationToken)
                : await this.signaryxBroker.CreateProviderSignedDocumentAsync(
                    SampleTenant.Id, agreementView.Id, cancellationToken);

            List<PdfSignature> pdfSignatures =
                await this.signaryxBroker.CheckDocumentSignaturesAsync(
                    SampleTenant.Id, signedDocument.Id, cancellationToken);

            return new SignedDocumentView
            {
                Name = signedDocument.Name,
                Version = signedDocument.Version,
                Hash = signedDocument.Hash,
                Content = await ReadContentAsync(signedDocument, cancellationToken),
                Signatures = pdfSignatures
            };
        }, cancellationToken);

        private async ValueTask<byte[]> ReadContentAsync(Document document, CancellationToken cancellationToken)
        {
            await using Stream content =
                await this.signaryxBroker.RetrieveDocumentContentAsync(document, cancellationToken);

            using var copy = new MemoryStream();
            await content.CopyToAsync(copy, cancellationToken);

            return copy.ToArray();
        }
    }
}
