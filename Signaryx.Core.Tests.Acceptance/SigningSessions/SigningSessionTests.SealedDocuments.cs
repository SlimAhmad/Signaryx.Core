// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Clients.SignedDocuments.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.SigningSessions
{
    public partial class SigningSessionTests
    {
        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSealSignedDocumentAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.CreateSealingClient(databaseName);

            (SigningSession signingSession, List<SignatureField> signatureFields) =
                await CompleteSigningSessionAsync(signaryxClient, cancellationToken);

            // when
            Document signedDocument =
                await signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            Document repeatedDocument =
                await signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            List<PdfSignature> signedDocumentSignatures =
                await signaryxClient.SignedDocuments.CheckDocumentSignaturesAsync(
                    signingSession.TenantId, signedDocument.Id, cancellationToken);

            List<PdfSignature> originalDocumentSignatures =
                await signaryxClient.SignedDocuments.CheckDocumentSignaturesAsync(
                    signingSession.TenantId, signingSession.DocumentId, cancellationToken);

            await using Stream signedContent =
                await signaryxClient.Documents.RetrieveDocumentContentAsync(signedDocument, cancellationToken);

            // then
            signedDocument.Version.Should().Be(2);
            repeatedDocument.Hash.Should().Be(signedDocument.Hash);
            originalDocumentSignatures.Should().BeEmpty();
            PdfSignature seal = signedDocumentSignatures.Should().ContainSingle().Subject;
            seal.Status.Should().Be(PdfSignatureStatus.Valid, seal.StatusReason);
            seal.SignerName.Should().Contain("Acme");
            seal.HasTrustedTimestamp.Should().BeTrue();

            GetSignatureColours(signedContent, signatureFields)
                .Should().Equal(SKColors.Red);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSealSignedDocumentWithoutSignatureFieldsAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.CreateSealingClient(databaseName);

            (SigningSession signingSession, _) =
                await CompleteSigningSessionAsync(signaryxClient, cancellationToken, hasSignatureFields: false);

            // when
            Document signedDocument =
                await signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            List<PdfSignature> pdfSignatures =
                await signaryxClient.SignedDocuments.CheckDocumentSignaturesAsync(
                    signingSession.TenantId, signedDocument.Id, cancellationToken);

            // The sealed document is still found by a client that has no certificate.
            Document documentWithoutCertificate =
                await this.clientBroker.GetClient(databaseName).SignedDocuments.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            signedDocument.Version.Should().Be(2);
            pdfSignatures.Should().ContainSingle().Which.Status.Should().Be(PdfSignatureStatus.Valid);
            documentWithoutCertificate.Id.Should().Be(signedDocument.Id);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldFindChangeInSealedDocumentAsync(string databaseName)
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

            await using Stream signedContent =
                await signaryxClient.Documents.RetrieveDocumentContentAsync(signedDocument, cancellationToken);

            Guid changedDocumentId = Guid.NewGuid();

            var changedDocument = new Document
            {
                Id = changedDocumentId,
                TenantId = signingSession.TenantId,
                OriginalDocumentId = changedDocumentId,
                Version = 1,
                Name = signedDocument.Name,
                ContentType = signedDocument.ContentType,
                CreatedDate = DateTimeOffset.UtcNow
            };

            await signaryxClient.Documents.AddDocumentAsync(
                changedDocument, await ChangePdfAsync(signedContent, cancellationToken), cancellationToken);

            // when
            List<PdfSignature> pdfSignatures =
                await signaryxClient.SignedDocuments.CheckDocumentSignaturesAsync(
                    signingSession.TenantId, changedDocumentId, cancellationToken);

            // then
            pdfSignatures.Should().ContainSingle().Which.Status.Should().Be(PdfSignatureStatus.Invalid);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldNotStoreUnsealedDocumentIfTimestampServerIsDownAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.CreateSealingClient(
                    databaseName, timestampServer: new Uri("http://127.0.0.1:1/"));

            (SigningSession signingSession, _) =
                await CompleteSigningSessionAsync(signaryxClient, cancellationToken);

            // when
            ValueTask<Document> createSignedDocumentTask =
                signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            await Assert.ThrowsAsync<SignedDocumentClientDependencyException>(
                createSignedDocumentTask.AsTask);

            ISignaryxClient repairedClient =
                this.clientBroker.CreateSealingClient(databaseName);

            Document signedDocument =
                await repairedClient.SignedDocuments.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            List<PdfSignature> pdfSignatures =
                await repairedClient.SignedDocuments.CheckDocumentSignaturesAsync(
                    signingSession.TenantId, signedDocument.Id, cancellationToken);

            // then
            signedDocument.Version.Should().Be(2);
            pdfSignatures.Should().ContainSingle().Which.Status.Should().Be(PdfSignatureStatus.Valid);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseToCheckDocumentOfAnotherTenantAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            // when
            ValueTask<List<PdfSignature>> checkDocumentSignaturesTask =
                signaryxClient.SignedDocuments.CheckDocumentSignaturesAsync(
                    tenantId: Guid.NewGuid(), signingSession.DocumentId, cancellationToken);

            // then
            await Assert.ThrowsAsync<SignedDocumentClientValidationException>(
                checkDocumentSignaturesTask.AsTask);
        }

        private static async Task<(SigningSession, List<SignatureField>)> CompleteSigningSessionAsync(
            ISignaryxClient signaryxClient,
            CancellationToken cancellationToken,
            bool hasSignatureFields = true)
        {
            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1]);

            List<SignatureField> signatureFields = hasSignatureFields
                ? CreateSignatureFields(signingSession, participants)
                : [];

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields, cancellationToken);

            await signaryxClient.SigningSessions.SignDocumentAsync(
                CreateSigningAction(signingSession, participants[0]),
                hasSignatureFields ? CreateImage(SKColors.Red) : null,
                cancellationToken);

            return (signingSession, signatureFields);
        }

        // Changes the version in the first line, which the seal covers and readers ignore.
        private static async Task<Stream> ChangePdfAsync(Stream pdf, CancellationToken cancellationToken)
        {
            var changedPdf = new MemoryStream();
            await pdf.CopyToAsync(changedPdf, cancellationToken);
            changedPdf.Position = "%PDF-1.".Length;
            int version = changedPdf.ReadByte();
            changedPdf.Position--;
            changedPdf.WriteByte((byte)(version == '7' ? '6' : '7'));
            changedPdf.Position = 0;

            return changedPdf;
        }
    }
}
