// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Pdf;
using Signaryx.Pdf.Models.Exceptions;
using Signaryx.Pdf.Models.Seals;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public partial class PdfEngineTests
    {
        [Fact]
        public void ShouldThrowInvalidPdfSealOptionsExceptionIfSealOptionsAreInvalid()
        {
            // given
            var invalidSealOptions = new PdfSealOptions
            {
                Certificate = null,
                IssuerCertificates = null,
                Level = PdfSealLevel.Timestamped,
                TimestampServer = null,
                TimestampIssuerCertificates = [null]
            };

            // when
            InvalidPdfSealOptionsException actualException =
                Assert.Throws<InvalidPdfSealOptionsException>(() => new PdfEngine(invalidSealOptions));

            // then
            actualException.Message.Should()
                .Be("PDF seal options are invalid, fix the errors and try again.");

            actualException.Data.Keys.Should().BeEquivalentTo(
                new[]
                {
                    nameof(PdfSealOptions.Certificate),
                    nameof(PdfSealOptions.IssuerCertificates),
                    nameof(PdfSealOptions.TimestampServer),
                    nameof(PdfSealOptions.TimestampIssuerCertificates)
                });
        }

        [Theory]
        [InlineData("timestamps")]
        [InlineData("ftp://timestamps.example")]
        public void ShouldThrowInvalidPdfSealOptionsExceptionIfKeyOrAddressIsInvalid(string invalidAddress)
        {
            // given
            using X509Certificate2 certificate =
                this.certificateAuthorityBroker.IssueCertificate("Acme");

            using X509Certificate2 certificateWithoutKey =
                X509CertificateLoader.LoadCertificate(certificate.RawData);

            var invalidSealOptions = new PdfSealOptions
            {
                Certificate = certificateWithoutKey,
                Level = PdfSealLevel.LongTerm,
                TimestampServer = new Uri(invalidAddress, UriKind.RelativeOrAbsolute)
            };

            // when
            InvalidPdfSealOptionsException actualException =
                Assert.Throws<InvalidPdfSealOptionsException>(() => new PdfEngine(invalidSealOptions));

            // then
            actualException.Data.Keys.Should().BeEquivalentTo(
                new[] { nameof(PdfSealOptions.Key), nameof(PdfSealOptions.TimestampServer) });
        }
    }
}
