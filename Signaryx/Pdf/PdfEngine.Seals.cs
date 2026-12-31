// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using SimpleSign.Core.Signing;
using SimpleSign.PAdES;
using SimpleSign.PAdES.Inspection;
using SimpleSign.PAdES.Signing;

namespace Signaryx.Pdf
{
    public partial class PdfEngine
    {
        public async ValueTask<bool> CanSealPdfsAsync(CancellationToken cancellationToken = default) =>
            this.sealOptions is not null;

        public ValueTask<Stream> SealPdfAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch<Stream>(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateCanSeal();
            byte[] pdf = await ReadPdfAsync(content, cancellationToken);
            PdfInspectionResult inspection = await InspectPdfAsync(pdf, cancellationToken);
            ValidateCanBeSealed(inspection);

            PadesSigningResult signingResult =
                await CreateSigner(pdf, inspection).SignWithDetailsAsync(cancellationToken);

            ValidateSealLevel(signingResult);

            return new MemoryStream(signingResult.SignedArtifact);
        });

        public ValueTask<Stream> RenewPdfSealAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch<Stream>(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateCanRenewSeal();
            byte[] pdf = await ReadPdfAsync(content, cancellationToken);

            List<PdfSignature> pdfSignatures = await FindPdfSignaturesAsync(pdf, cancellationToken);
            ValidateHasSignature(pdfSignatures);
            ValidateSignaturesAreValid(pdfSignatures);

            // Only adds to the end of the file, so the signatures stay intact.
            PadesAugmentationResult renewal = await PadesAugmenter.Document(pdf)
                .WithHttpClientProvider(this.httpClientProvider)
                .WithTimestamp(new TimestampOptions(this.sealOptions.TimestampServer))
                .WithTrustAnchors(new PdfTrustAnchorProvider(GetIssuerCertificates()))
                .RenewArchive()
                .AugmentAsync(cancellationToken);

            ValidateRenewalLevel(renewal);

            return new MemoryStream(renewal.Document);
        });

        private PadesSignerBuilder CreateSigner(byte[] pdf, PdfInspectionResult inspection)
        {
            List<X509Certificate2> issuerCertificates = GetIssuerCertificates();

            PadesSignerBuilder signer = PadesSigner.Document(pdf)
                .WithHttpClientProvider(this.httpClientProvider)
                .WithLevel(CreateLevel())
                .WithTrustAnchors(new PdfTrustAnchorProvider(issuerCertificates));

            signer = this.sealOptions.Key is null
                ? signer.WithCertificate(this.sealOptions.Certificate, issuerCertificates)
                : signer.WithExternalSigner(
                    this.sealOptions.Certificate,
                    new PdfSealKeySigner(this.sealOptions.Key),
                    issuerCertificates);

            // Only the first signature in a PDF can forbid every later change.
            return inspection.HasSignatures
                ? signer
                : signer.AsCertification(CertificationLevel.NoChanges);
        }

        // For a long-term seal the library only finds the timestamp server's issuers among the signer's.
        private List<X509Certificate2> GetIssuerCertificates() =>
            [.. this.sealOptions.IssuerCertificates, .. this.sealOptions.TimestampIssuerCertificates];

        private AdesBaselineProfile CreateLevel()
        {
            return this.sealOptions.Level switch
            {
                PdfSealLevel.Basic => AdesBaselineProfile.Basic(),

                PdfSealLevel.LongTerm => AdesBaselineProfile.LongTerm(
                    new TimestampOptions(this.sealOptions.TimestampServer),
                    new LongTermValidationOptions()),

                PdfSealLevel.Archive => AdesBaselineProfile.Archive(
                    new TimestampOptions(this.sealOptions.TimestampServer),
                    new LongTermValidationOptions()),

                _ => AdesBaselineProfile.Timestamped(
                    new TimestampOptions(this.sealOptions.TimestampServer))
            };
        }
    }
}
