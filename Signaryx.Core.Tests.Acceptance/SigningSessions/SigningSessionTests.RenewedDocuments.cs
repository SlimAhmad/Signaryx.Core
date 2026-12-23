// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Clients.SignedDocuments.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.SigningSessions
{
    public partial class SigningSessionTests
    {
        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRenewSignedDocumentAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.CreateSealingClient(databaseName);

            (SigningSession signingSession, _) =
                await CompleteSigningSessionAsync(signaryxClient, cancellationToken);

            Document signedDocument =
                await signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // when
            Document renewedDocument =
                await signaryxClient.SignedDocuments.RenewSignedDocumentAsync(
                    signingSession.TenantId, signedDocument.Id, cancellationToken);

            Document repeatedDocument =
                await signaryxClient.SignedDocuments.RenewSignedDocumentAsync(
                    signingSession.TenantId, signedDocument.Id, cancellationToken);

            Document documentRenewedTwice =
                await signaryxClient.SignedDocuments.RenewSignedDocumentAsync(
                    signingSession.TenantId, renewedDocument.Id, cancellationToken);

            // The signers' next download asks for the signed document of their session.
            Document foundDocument =
                await signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            List<PdfSignature> pdfSignatures =
                await signaryxClient.SignedDocuments.CheckDocumentSignaturesAsync(
                    signingSession.TenantId, documentRenewedTwice.Id, cancellationToken);

            byte[] signedPdf = await ReadDocumentAsync(signaryxClient, signedDocument, cancellationToken);
            byte[] renewedPdf = await ReadDocumentAsync(signaryxClient, renewedDocument, cancellationToken);

            // then
            signedDocument.Version.Should().Be(2);
            renewedDocument.Version.Should().Be(3);
            repeatedDocument.Id.Should().Be(renewedDocument.Id);
            documentRenewedTwice.Version.Should().Be(4);
            foundDocument.Id.Should().Be(documentRenewedTwice.Id);
            renewedPdf.Should().StartWith(signedPdf);
            renewedPdf.Length.Should().BeGreaterThan(signedPdf.Length);
            PdfSignature seal = pdfSignatures.Should().ContainSingle().Subject;
            seal.Status.Should().Be(PdfSignatureStatus.Valid, seal.StatusReason);

            seal.RenewBeforeDate.Should()
                .Be(this.clientBroker.CertificateAuthorityBroker.TimestampExpiryDate);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseToRenewDocumentThatIsNotSignedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.CreateSealingClient(databaseName);

            (SigningSession signingSession, _) =
                await CompleteSigningSessionAsync(signaryxClient, cancellationToken);

            // when
            ValueTask<Document> renewSignedDocumentTask =
                signaryxClient.SignedDocuments.RenewSignedDocumentAsync(
                    signingSession.TenantId, signingSession.DocumentId, cancellationToken);

            // then
            await Assert.ThrowsAsync<SignedDocumentClientValidationException>(
                renewSignedDocumentTask.AsTask);
        }

        private static async ValueTask<byte[]> ReadDocumentAsync(
            ISignaryxClient signaryxClient,
            Document document,
            CancellationToken cancellationToken)
        {
            await using Stream content =
                await signaryxClient.Documents.RetrieveDocumentContentAsync(document, cancellationToken);

            using var memoryStream = new MemoryStream();
            await content.CopyToAsync(memoryStream, cancellationToken);

            return memoryStream.ToArray();
        }
    }
}
