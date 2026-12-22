// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using PdfSharp.Pdf;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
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
        public async Task ShouldStoreSignatureFieldsOnceIfRequestIsRepeatedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 1]);

            List<SignatureField> signatureFields =
                CreateSignatureFields(signingSession, participants);

            // when
            await signaryxClient.SigningSessions.CreateSigningSessionAsync(
                signingSession, participants, signatureFields, cancellationToken);

            await signaryxClient.SigningSessions.CreateSigningSessionAsync(
                signingSession, participants, signatureFields, cancellationToken);

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            List<SignatureField> storedSignatureFields =
                await storageBroker.SelectSignatureFieldsBySigningSessionIdAsync(
                    signingSession.Id, cancellationToken);

            // then
            storedSignatureFields.Select(signatureField => signatureField.Id)
                .Should().BeEquivalentTo(signatureFields.Select(signatureField => signatureField.Id));
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseSessionIfSignatureFieldIsOnMissingPageAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1]);

            List<SignatureField> signatureFields =
                CreateSignatureFields(signingSession, participants);

            signatureFields[0].PageNumber = 2;

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                signaryxClient.SigningSessions.CreateSigningSessionAsync(
                    signingSession, participants, signatureFields, cancellationToken);

            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                createSigningSessionTask.AsTask);

            ValueTask<SigningSession> retrieveSigningSessionTask =
                signaryxClient.SigningSessions.RetrieveSigningSessionByIdAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                retrieveSigningSessionTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldOnlySaveSignatureOfParticipantWhoSignedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 1]);

            List<SignatureField> signatureFields =
                CreateSignatureFields(signingSession, participants);

            byte[] signatureImage = CreateImage(SKColors.Red);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields, cancellationToken);

            // when
            await signaryxClient.SigningSessions.SignDocumentAsync(
                CreateSigningAction(signingSession, participants[0]), signatureImage, cancellationToken);

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            List<SignatureField> storedSignatureFields =
                await storageBroker.SelectSignatureFieldsBySigningSessionIdAsync(
                    signingSession.Id, cancellationToken);

            // then
            SignatureField signedSignatureField =
                storedSignatureFields.Single(signatureField => signatureField.Id == signatureFields[0].Id);

            SignatureField unsignedSignatureField =
                storedSignatureFields.Single(signatureField => signatureField.Id == signatureFields[1].Id);

            signedSignatureField.Image.Should().Equal(signatureImage);
            signedSignatureField.SignedDate.Should().NotBeNull();
            unsignedSignatureField.Image.Should().BeNull();
            unsignedSignatureField.SignedDate.Should().BeNull();
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldNotRecordSignatureIfImageCannotBeStampedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1]);

            List<SignatureField> signatureFields =
                CreateSignatureFields(signingSession, participants);

            byte[] invalidImage = Guid.NewGuid().ToByteArray();

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields, cancellationToken);

            // when
            ValueTask<SigningSession> signDocumentTask =
                signaryxClient.SigningSessions.SignDocumentAsync(
                    CreateSigningAction(signingSession, participants[0]), invalidImage, cancellationToken);

            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                signDocumentTask.AsTask);

            List<AuditEvent> auditTrail =
                await signaryxClient.SigningSessions.RetrieveAuditTrailAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            auditTrail.Should().NotContain(auditEvent =>
                auditEvent.Type == AuditEventType.ParticipantSigned);
        }

        // Places the signatures side by side, one for each participant.
        private static List<SignatureField> CreateSignatureFields(
            SigningSession signingSession,
            List<Participant> participants)
        {
            return participants.Select((participant, index) =>
                new SignatureField
                {
                    Id = Guid.NewGuid(),
                    TenantId = signingSession.TenantId,
                    SigningSessionId = signingSession.Id,
                    ParticipantId = participant.Id,
                    PageNumber = 1,
                    Left = 0.1 + (0.4 * index),
                    Top = 0.8,
                    Width = 0.2,
                    Height = 0.1,
                    CreatedDate = signingSession.CreatedDate
                }).ToList();
        }

        private static byte[] CreateImage(SKColor colour)
        {
            using var bitmap = new SKBitmap(width: 40, height: 20);
            bitmap.Erase(colour);
            using SKData data = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return data.ToArray();
        }

        private static byte[] CreatePdf()
        {
            using var document = new PdfDocument();
            document.AddPage();
            using var pdf = new MemoryStream();
            document.Save(pdf);

            return pdf.ToArray();
        }
    }
}
