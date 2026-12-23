// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EFxceptions.Models.Exceptions;
using FluentAssertions;
using FluentAssertions.Extensions;
using Force.DeepCloner;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.Storages
{
    [Collection(nameof(ClientTestCollection))]
    public class StorageBrokerTests
    {
        private readonly ClientBroker clientBroker;

        public StorageBrokerTests(ClientBroker clientBroker) =>
            this.clientBroker = clientBroker;

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldInsertDocumentAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            DateTimeOffset localDate = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(1));
            Document inputDocument = CreateDocument(localDate);
            Document expectedDocument = inputDocument.DeepClone();

            // when
            await storageBroker.InsertDocumentAsync(inputDocument, cancellationToken);

            Document actualDocument =
                await storageBroker.Documents.SingleAsync(
                    document => document.Id == inputDocument.Id, cancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument, options =>
                options.Using<DateTimeOffset>(context =>
                    context.Subject.Should().BeCloseTo(context.Expectation, 1.Microseconds()))
                        .WhenTypeIs<DateTimeOffset>());
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldThrowDuplicateKeyExceptionOnInsertIfDocumentIdExistsAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            Document existingDocument = CreateDocument(DateTimeOffset.UtcNow);
            Document duplicateDocument = CreateDocument(DateTimeOffset.UtcNow);
            duplicateDocument.Id = existingDocument.Id;
            await storageBroker.InsertDocumentAsync(existingDocument, cancellationToken);

            // when
            ValueTask<Document> insertDocumentTask =
                storageBroker.InsertDocumentAsync(duplicateDocument, cancellationToken);

            // then
            await Assert.ThrowsAsync<DuplicateKeyException>(insertDocumentTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldThrowUniqueIndexExceptionOnInsertIfVersionExistsAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            Document existingDocument = CreateDocument(DateTimeOffset.UtcNow);
            Document duplicateDocument = CreateDocument(DateTimeOffset.UtcNow);
            duplicateDocument.OriginalDocumentId = existingDocument.OriginalDocumentId;
            await storageBroker.InsertDocumentAsync(existingDocument, cancellationToken);

            // when
            ValueTask<Document> insertDocumentTask =
                storageBroker.InsertDocumentAsync(duplicateDocument, cancellationToken);

            // then
            await Assert.ThrowsAsync<DuplicateKeyWithUniqueIndexException>(insertDocumentTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldInsertSignatureIdentityAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SignatureIdentity inputSignatureIdentity = CreateSignatureIdentity(DateTimeOffset.UtcNow);
            SignatureIdentity expectedSignatureIdentity = inputSignatureIdentity.DeepClone();

            // when
            await storageBroker.InsertSignatureIdentityAsync(inputSignatureIdentity, cancellationToken);

            SignatureIdentity actualSignatureIdentity =
                await storageBroker.SignatureIdentities.SingleAsync(
                    signatureIdentity => signatureIdentity.Id == inputSignatureIdentity.Id, cancellationToken);

            // then
            actualSignatureIdentity.Should().BeEquivalentTo(expectedSignatureIdentity, options =>
                options.Using<DateTimeOffset>(context =>
                    context.Subject.Should().BeCloseTo(context.Expectation, 1.Microseconds()))
                        .WhenTypeIs<DateTimeOffset>());
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldInsertApprovalAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            Approval inputApproval = CreateApproval(DateTimeOffset.UtcNow);
            Approval expectedApproval = inputApproval.DeepClone();

            // when
            await storageBroker.InsertApprovalAsync(inputApproval, cancellationToken);

            Approval actualApproval =
                await storageBroker.Approvals.SingleAsync(
                    approval => approval.Id == inputApproval.Id, cancellationToken);

            // then
            actualApproval.Should().BeEquivalentTo(expectedApproval, options =>
                options.Using<DateTimeOffset>(context =>
                    context.Subject.Should().BeCloseTo(context.Expectation, 1.Microseconds()))
                        .WhenTypeIs<DateTimeOffset>());
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldInsertSigningSessionAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SigningSession inputSigningSession = CreateSigningSession(DateTimeOffset.UtcNow);
            SigningSession expectedSigningSession = inputSigningSession.DeepClone();

            // when
            await storageBroker.InsertSigningSessionAsync(inputSigningSession, cancellationToken);

            SigningSession actualSigningSession =
                await storageBroker.SigningSessions.SingleAsync(
                    signingSession => signingSession.Id == inputSigningSession.Id, cancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession, options =>
                options.Using<DateTimeOffset>(context =>
                    context.Subject.Should().BeCloseTo(context.Expectation, 1.Microseconds()))
                        .WhenTypeIs<DateTimeOffset>());
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldInsertParticipantAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            Participant inputParticipant = CreateParticipant(DateTimeOffset.UtcNow);
            Participant expectedParticipant = inputParticipant.DeepClone();

            // when
            await storageBroker.InsertParticipantAsync(inputParticipant, cancellationToken);

            Participant actualParticipant =
                await storageBroker.Participants.SingleAsync(
                    participant => participant.Id == inputParticipant.Id, cancellationToken);

            // then
            actualParticipant.Should().BeEquivalentTo(expectedParticipant, options =>
                options.Using<DateTimeOffset>(context =>
                    context.Subject.Should().BeCloseTo(context.Expectation, 1.Microseconds()))
                        .WhenTypeIs<DateTimeOffset>());
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldInsertAuditEventAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            AuditEvent inputAuditEvent = CreateAuditEvent(DateTimeOffset.UtcNow);
            AuditEvent expectedAuditEvent = inputAuditEvent.DeepClone();

            // when
            await storageBroker.InsertAuditEventAsync(inputAuditEvent, cancellationToken);

            AuditEvent actualAuditEvent =
                await storageBroker.AuditEvents.SingleAsync(
                    auditEvent => auditEvent.Id == inputAuditEvent.Id, cancellationToken);

            // then
            actualAuditEvent.Should().BeEquivalentTo(expectedAuditEvent, options =>
                options.Using<DateTimeOffset>(context =>
                    context.Subject.Should().BeCloseTo(context.Expectation, 1.Microseconds()))
                        .WhenTypeIs<DateTimeOffset>());
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldInsertSignatureFieldAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SignatureField inputSignatureField = CreateSignatureField(DateTimeOffset.UtcNow);
            SignatureField expectedSignatureField = inputSignatureField.DeepClone();

            // when
            await storageBroker.InsertSignatureFieldAsync(inputSignatureField, cancellationToken);

            SignatureField actualSignatureField =
                await storageBroker.SignatureFields.SingleAsync(
                    signatureField => signatureField.Id == inputSignatureField.Id, cancellationToken);

            // then
            actualSignatureField.Should().BeEquivalentTo(expectedSignatureField, options =>
                options.Using<DateTimeOffset>(context =>
                    context.Subject.Should().BeCloseTo(context.Expectation, 1.Microseconds()))
                        .WhenTypeIs<DateTimeOffset>());
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldInsertSigningCodeAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SigningCode inputSigningCode = CreateSigningCode(DateTimeOffset.UtcNow);
            SigningCode expectedSigningCode = inputSigningCode.DeepClone();

            // when
            await storageBroker.InsertSigningCodeAsync(inputSigningCode, cancellationToken);

            SigningCode actualSigningCode =
                await storageBroker.SigningCodes.SingleAsync(
                    signingCode => signingCode.Id == inputSigningCode.Id, cancellationToken);

            // then
            actualSigningCode.Should().BeEquivalentTo(expectedSigningCode, options =>
                options.Using<DateTimeOffset>(context =>
                    context.Subject.Should().BeCloseTo(context.Expectation, 1.Microseconds()))
                        .WhenTypeIs<DateTimeOffset>());
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldInsertProviderRequestAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ProviderRequest inputProviderRequest = CreateProviderRequest(DateTimeOffset.UtcNow);
            ProviderRequest expectedProviderRequest = inputProviderRequest.DeepClone();

            // when
            await storageBroker.InsertProviderRequestAsync(inputProviderRequest, cancellationToken);

            ProviderRequest actualProviderRequest =
                await storageBroker.ProviderRequests.SingleAsync(
                    providerRequest => providerRequest.Id == inputProviderRequest.Id, cancellationToken);

            // then
            actualProviderRequest.Should().BeEquivalentTo(expectedProviderRequest, options =>
                options.Using<DateTimeOffset>(context =>
                    context.Subject.Should().BeCloseTo(context.Expectation, 1.Microseconds()))
                        .WhenTypeIs<DateTimeOffset>());
        }

        private static Document CreateDocument(DateTimeOffset createdDate)
        {
            Guid documentId = Guid.NewGuid();

            return new Document
            {
                Id = documentId,
                TenantId = Guid.NewGuid(),
                OriginalDocumentId = documentId,
                Version = 1,
                Name = "Offer letter.pdf",
                ContentType = "application/pdf",
                FileReference = documentId.ToString(),
                Hash = $"{Guid.NewGuid():N}{Guid.NewGuid():N}",
                Size = 1,
                CreatedDate = createdDate
            };
        }

        private static SignatureIdentity CreateSignatureIdentity(DateTimeOffset createdDate)
        {
            return new SignatureIdentity
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                UserId = Guid.NewGuid().ToString(),
                Name = "Ada Obi",
                Title = "Business Development Manager",
                Image = Guid.NewGuid().ToByteArray(),
                EffectiveDate = createdDate,
                RevokedDate = null,
                CreatedDate = createdDate
            };
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSelectSignatureIdentityByIdAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SignatureIdentity existingSignatureIdentity = CreateSignatureIdentity(DateTimeOffset.UtcNow);
            await storageBroker.InsertSignatureIdentityAsync(existingSignatureIdentity, cancellationToken);

            // when
            SignatureIdentity actualSignatureIdentity =
                await storageBroker.SelectSignatureIdentityByIdAsync(
                    existingSignatureIdentity.Id, cancellationToken);

            SignatureIdentity missingSignatureIdentity =
                await storageBroker.SelectSignatureIdentityByIdAsync(
                    Guid.NewGuid(), cancellationToken);

            // then
            actualSignatureIdentity.Image.Should().Equal(existingSignatureIdentity.Image);
            missingSignatureIdentity.Should().BeNull();
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldThrowUniqueIndexExceptionOnInsertIfDocumentIsApprovedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            Approval existingApproval = CreateApproval(DateTimeOffset.UtcNow);
            Approval duplicateApproval = CreateApproval(DateTimeOffset.UtcNow);
            duplicateApproval.DocumentId = existingApproval.DocumentId;
            await storageBroker.InsertApprovalAsync(existingApproval, cancellationToken);

            // when
            ValueTask<Approval> insertApprovalTask =
                storageBroker.InsertApprovalAsync(duplicateApproval, cancellationToken);

            // then
            await Assert.ThrowsAsync<DuplicateKeyWithUniqueIndexException>(insertApprovalTask.AsTask);
        }

        private static Approval CreateApproval(DateTimeOffset createdDate)
        {
            return new Approval
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                DocumentId = Guid.NewGuid(),
                DocumentHash = $"{Guid.NewGuid():N}{Guid.NewGuid():N}",
                SignatureIdentityId = Guid.NewGuid(),
                ApproverId = Guid.NewGuid().ToString(),
                CreatedDate = createdDate
            };
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSelectApprovalsByDocumentIdAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            Approval existingApproval = CreateApproval(DateTimeOffset.UtcNow);
            Approval otherApproval = CreateApproval(DateTimeOffset.UtcNow);
            await storageBroker.InsertApprovalAsync(existingApproval, cancellationToken);
            await storageBroker.InsertApprovalAsync(otherApproval, cancellationToken);

            // when
            List<Approval> actualApprovals =
                await storageBroker.SelectApprovalsByDocumentIdAsync(
                    existingApproval.DocumentId, cancellationToken);

            // then
            actualApprovals.Should().ContainSingle()
                .Which.Id.Should().Be(existingApproval.Id);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldUpdateSignatureIdentityAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SignatureIdentity signatureIdentity = CreateSignatureIdentity(DateTimeOffset.UtcNow);
            await storageBroker.InsertSignatureIdentityAsync(signatureIdentity, cancellationToken);
            signatureIdentity.RevokedDate = DateTimeOffset.UtcNow;

            // when
            await storageBroker.UpdateSignatureIdentityAsync(signatureIdentity, cancellationToken);

            SignatureIdentity actualSignatureIdentity =
                await storageBroker.SelectSignatureIdentityByIdAsync(signatureIdentity.Id, cancellationToken);

            // then
            actualSignatureIdentity.RevokedDate.Should().BeCloseTo(
                signatureIdentity.RevokedDate.Value, precision: TimeSpan.FromMilliseconds(1));
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSelectDocumentByIdAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            Document existingDocument = CreateDocument(DateTimeOffset.UtcNow);
            await storageBroker.InsertDocumentAsync(existingDocument, cancellationToken);

            // when
            Document actualDocument =
                await storageBroker.SelectDocumentByIdAsync(existingDocument.Id, cancellationToken);

            Document missingDocument =
                await storageBroker.SelectDocumentByIdAsync(Guid.NewGuid(), cancellationToken);

            // then
            actualDocument.Hash.Should().Be(existingDocument.Hash);
            missingDocument.Should().BeNull();
        }

        private static SigningSession CreateSigningSession(DateTimeOffset createdDate)
        {
            return new SigningSession
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                DocumentId = Guid.NewGuid(),
                DocumentHash = $"{Guid.NewGuid():N}{Guid.NewGuid():N}",
                Status = SigningSessionStatus.Created,
                ExpirationDate = null,
                CreatedBy = Guid.NewGuid().ToString(),
                CreatedDate = createdDate,
                UpdatedDate = createdDate
            };
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSelectSigningSessionByIdAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SigningSession existingSigningSession = CreateSigningSession(DateTimeOffset.UtcNow);
            await storageBroker.InsertSigningSessionAsync(existingSigningSession, cancellationToken);

            // when
            SigningSession actualSigningSession =
                await storageBroker.SelectSigningSessionByIdAsync(
                    existingSigningSession.Id, cancellationToken);

            SigningSession noSigningSession =
                await storageBroker.SelectSigningSessionByIdAsync(
                    Guid.NewGuid(), cancellationToken);

            // then
            actualSigningSession.Id.Should().Be(existingSigningSession.Id);
            noSigningSession.Should().BeNull();
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldUpdateSigningSessionAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SigningSession storageSigningSession = CreateSigningSession(DateTimeOffset.UtcNow);
            await storageBroker.InsertSigningSessionAsync(storageSigningSession, cancellationToken);
            SigningSession signingSession = storageSigningSession.DeepClone();
            signingSession.Status = SigningSessionStatus.InProgress;
            signingSession.UpdatedDate = DateTimeOffset.UtcNow;

            // when
            await storageBroker.UpdateSigningSessionAsync(signingSession, storageSigningSession, cancellationToken);

            SigningSession actualSigningSession =
                await storageBroker.SigningSessions.SingleAsync(
                    storedSigningSession => storedSigningSession.Id == signingSession.Id, cancellationToken);

            // then
            actualSigningSession.Status.Should().Be(signingSession.Status);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldThrowConcurrencyExceptionOnUpdateIfSigningSessionStatusChangedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SigningSession storageSigningSession = CreateSigningSession(DateTimeOffset.UtcNow);
            await storageBroker.InsertSigningSessionAsync(storageSigningSession, cancellationToken);
            SigningSession signingSession = storageSigningSession.DeepClone();
            signingSession.Status = SigningSessionStatus.InProgress;
            signingSession.UpdatedDate = DateTimeOffset.UtcNow;
            await storageBroker.UpdateSigningSessionAsync(signingSession, storageSigningSession, cancellationToken);

            // when
            ValueTask<SigningSession> updateSigningSessionTask =
                storageBroker.UpdateSigningSessionAsync(signingSession, storageSigningSession, cancellationToken);

            // then
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(updateSigningSessionTask.AsTask);
        }

        private static Participant CreateParticipant(DateTimeOffset createdDate)
        {
            return new Participant
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                SigningSessionId = Guid.NewGuid(),
                Name = "Ada Obi",
                Email = "ada.obi@example.com",
                Role = "Customer",
                SigningOrder = 1,
                Status = ParticipantStatus.Pending,
                CompletedDate = null,
                CreatedDate = createdDate
            };
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSelectParticipantsBySigningSessionIdAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            Participant existingParticipant = CreateParticipant(DateTimeOffset.UtcNow);
            Participant otherParticipant = CreateParticipant(DateTimeOffset.UtcNow);
            await storageBroker.InsertParticipantAsync(existingParticipant, cancellationToken);
            await storageBroker.InsertParticipantAsync(otherParticipant, cancellationToken);

            // when
            List<Participant> actualParticipants =
                await storageBroker.SelectParticipantsBySigningSessionIdAsync(
                    existingParticipant.SigningSessionId, cancellationToken);

            // then
            actualParticipants.Should().ContainSingle()
                .Which.Id.Should().Be(existingParticipant.Id);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldUpdateParticipantAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            Participant storageParticipant = CreateParticipant(DateTimeOffset.UtcNow);
            await storageBroker.InsertParticipantAsync(storageParticipant, cancellationToken);
            Participant participant = storageParticipant.DeepClone();
            participant.Status = ParticipantStatus.Signed;
            participant.CompletedDate = DateTimeOffset.UtcNow;

            // when
            await storageBroker.UpdateParticipantAsync(participant, storageParticipant, cancellationToken);

            Participant actualParticipant =
                await storageBroker.Participants.SingleAsync(
                    storedParticipant => storedParticipant.Id == participant.Id, cancellationToken);

            // then
            actualParticipant.Status.Should().Be(participant.Status);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldThrowConcurrencyExceptionOnUpdateIfParticipantStatusChangedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            Participant storageParticipant = CreateParticipant(DateTimeOffset.UtcNow);
            await storageBroker.InsertParticipantAsync(storageParticipant, cancellationToken);
            Participant participant = storageParticipant.DeepClone();
            participant.Status = ParticipantStatus.Signed;
            participant.CompletedDate = DateTimeOffset.UtcNow;
            await storageBroker.UpdateParticipantAsync(participant, storageParticipant, cancellationToken);

            // when
            ValueTask<Participant> updateParticipantTask =
                storageBroker.UpdateParticipantAsync(participant, storageParticipant, cancellationToken);

            // then
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(updateParticipantTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldThrowUniqueIndexExceptionOnInsertIfSequenceNumberIsTakenAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            AuditEvent existingAuditEvent = CreateAuditEvent(DateTimeOffset.UtcNow);
            AuditEvent duplicateAuditEvent = CreateAuditEvent(DateTimeOffset.UtcNow);
            duplicateAuditEvent.SigningSessionId = existingAuditEvent.SigningSessionId;
            await storageBroker.InsertAuditEventAsync(existingAuditEvent, cancellationToken);

            // when
            ValueTask<AuditEvent> insertAuditEventTask =
                storageBroker.InsertAuditEventAsync(duplicateAuditEvent, cancellationToken);

            // then
            await Assert.ThrowsAsync<DuplicateKeyWithUniqueIndexException>(insertAuditEventTask.AsTask);
        }

        private static AuditEvent CreateAuditEvent(DateTimeOffset createdDate)
        {
            return new AuditEvent
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                SigningSessionId = Guid.NewGuid(),
                ParticipantId = Guid.NewGuid(),
                SequenceNumber = 1,
                Type = AuditEventType.ParticipantSigned,
                ActorId = Guid.NewGuid().ToString(),
                Detail = "Signed on the customer portal",
                IpAddress = "203.0.113.7",
                UserAgent = "Mozilla/5.0",
                DocumentHash = $"{Guid.NewGuid():N}{Guid.NewGuid():N}",
                PreviousHash = null,
                Hash = $"{Guid.NewGuid():N}{Guid.NewGuid():N}",
                CreatedDate = createdDate
            };
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSelectAuditEventsBySigningSessionIdAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            AuditEvent existingAuditEvent = CreateAuditEvent(DateTimeOffset.UtcNow);
            AuditEvent otherAuditEvent = CreateAuditEvent(DateTimeOffset.UtcNow);
            await storageBroker.InsertAuditEventAsync(existingAuditEvent, cancellationToken);
            await storageBroker.InsertAuditEventAsync(otherAuditEvent, cancellationToken);

            // when
            List<AuditEvent> actualAuditEvents =
                await storageBroker.SelectAuditEventsBySigningSessionIdAsync(
                    existingAuditEvent.SigningSessionId, cancellationToken);

            // then
            actualAuditEvents.Should().ContainSingle()
                .Which.Id.Should().Be(existingAuditEvent.Id);
        }

        private static byte[] CreateRandomImage() =>
            [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, .. Guid.NewGuid().ToByteArray()];

        private static SignatureField CreateSignatureField(DateTimeOffset createdDate)
        {
            return new SignatureField
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                SigningSessionId = Guid.NewGuid(),
                ParticipantId = Guid.NewGuid(),
                PageNumber = 1,
                Left = 0.1,
                Top = 0.7,
                Width = 0.3,
                Height = 0.1,
                Image = null,
                SignedDate = null,
                CreatedDate = createdDate
            };
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSelectSignatureFieldsBySigningSessionIdAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SignatureField existingSignatureField = CreateSignatureField(DateTimeOffset.UtcNow);
            SignatureField otherSignatureField = CreateSignatureField(DateTimeOffset.UtcNow);
            await storageBroker.InsertSignatureFieldAsync(existingSignatureField, cancellationToken);
            await storageBroker.InsertSignatureFieldAsync(otherSignatureField, cancellationToken);

            // when
            List<SignatureField> actualSignatureFields =
                await storageBroker.SelectSignatureFieldsBySigningSessionIdAsync(
                    existingSignatureField.SigningSessionId, cancellationToken);

            // then
            actualSignatureFields.Should().ContainSingle()
                .Which.Id.Should().Be(existingSignatureField.Id);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldUpdateSignatureFieldAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SignatureField storageSignatureField = CreateSignatureField(DateTimeOffset.UtcNow);
            await storageBroker.InsertSignatureFieldAsync(storageSignatureField, cancellationToken);
            SignatureField signatureField = storageSignatureField.DeepClone();
            signatureField.Image = CreateRandomImage();
            signatureField.SignedDate = DateTimeOffset.UtcNow;

            // when
            await storageBroker.UpdateSignatureFieldAsync(signatureField, storageSignatureField, cancellationToken);

            SignatureField actualSignatureField =
                await storageBroker.SignatureFields.SingleAsync(
                    storedSignatureField => storedSignatureField.Id == signatureField.Id, cancellationToken);

            // then
            actualSignatureField.Image.Should().Equal(signatureField.Image);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldThrowConcurrencyExceptionOnUpdateIfSignatureFieldWasSignedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SignatureField storageSignatureField = CreateSignatureField(DateTimeOffset.UtcNow);
            await storageBroker.InsertSignatureFieldAsync(storageSignatureField, cancellationToken);
            SignatureField signatureField = storageSignatureField.DeepClone();
            signatureField.Image = CreateRandomImage();
            signatureField.SignedDate = DateTimeOffset.UtcNow;
            await storageBroker.UpdateSignatureFieldAsync(signatureField, storageSignatureField, cancellationToken);

            // when
            ValueTask<SignatureField> updateSignatureFieldTask =
                storageBroker.UpdateSignatureFieldAsync(signatureField, storageSignatureField, cancellationToken);

            // then
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(updateSignatureFieldTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSelectDocumentsByOriginalDocumentIdAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            Document originalDocument = CreateDocument(DateTimeOffset.UtcNow);
            Document nextDocument = CreateDocument(DateTimeOffset.UtcNow);
            Document otherDocument = CreateDocument(DateTimeOffset.UtcNow);
            nextDocument.OriginalDocumentId = originalDocument.Id;
            nextDocument.Version = 2;
            await storageBroker.InsertDocumentAsync(originalDocument, cancellationToken);
            await storageBroker.InsertDocumentAsync(nextDocument, cancellationToken);
            await storageBroker.InsertDocumentAsync(otherDocument, cancellationToken);

            // when
            List<Document> actualDocuments =
                await storageBroker.SelectDocumentsByOriginalDocumentIdAsync(
                    originalDocument.Id, cancellationToken);

            // then
            actualDocuments.Select(document => document.Id)
                .Should().BeEquivalentTo([originalDocument.Id, nextDocument.Id]);
        }

        private static SigningCode CreateSigningCode(DateTimeOffset createdDate)
        {
            return new SigningCode
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                SigningSessionId = Guid.NewGuid(),
                ParticipantId = Guid.NewGuid(),
                SendNumber = 1,
                Hash = "salt.hash",
                FailedAttempts = 0,
                Status = SigningCodeStatus.Pending,
                AttemptedDate = null,
                ExpirationDate = createdDate.AddMinutes(10),
                CreatedDate = createdDate
            };
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSelectSigningCodesByParticipantIdAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SigningCode existingSigningCode = CreateSigningCode(DateTimeOffset.UtcNow);
            SigningCode otherSigningCode = CreateSigningCode(DateTimeOffset.UtcNow);
            await storageBroker.InsertSigningCodeAsync(existingSigningCode, cancellationToken);
            await storageBroker.InsertSigningCodeAsync(otherSigningCode, cancellationToken);

            // when
            List<SigningCode> actualSigningCodes =
                await storageBroker.SelectSigningCodesByParticipantIdAsync(
                    existingSigningCode.ParticipantId, cancellationToken);

            // then
            actualSigningCodes.Should().ContainSingle()
                .Which.Id.Should().Be(existingSigningCode.Id);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldUpdateSigningCodeAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SigningCode storageSigningCode = CreateSigningCode(DateTimeOffset.UtcNow);
            await storageBroker.InsertSigningCodeAsync(storageSigningCode, cancellationToken);
            SigningCode signingCode = storageSigningCode.DeepClone();
            signingCode.Status = SigningCodeStatus.Used;
            signingCode.AttemptedDate = DateTimeOffset.UtcNow;

            // when
            await storageBroker.UpdateSigningCodeAsync(signingCode, storageSigningCode, cancellationToken);

            SigningCode actualSigningCode =
                await storageBroker.SigningCodes.SingleAsync(
                    storedSigningCode => storedSigningCode.Id == signingCode.Id, cancellationToken);

            // then
            actualSigningCode.Status.Should().Be(signingCode.Status);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldThrowConcurrencyExceptionOnUpdateIfSigningCodeStatusChangedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SigningCode storageSigningCode = CreateSigningCode(DateTimeOffset.UtcNow);
            await storageBroker.InsertSigningCodeAsync(storageSigningCode, cancellationToken);
            SigningCode signingCode = storageSigningCode.DeepClone();
            signingCode.Status = SigningCodeStatus.Used;
            signingCode.AttemptedDate = DateTimeOffset.UtcNow;
            await storageBroker.UpdateSigningCodeAsync(signingCode, storageSigningCode, cancellationToken);

            // when
            ValueTask<SigningCode> updateSigningCodeTask =
                storageBroker.UpdateSigningCodeAsync(signingCode, storageSigningCode, cancellationToken);

            // then
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(updateSigningCodeTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSelectSigningSessionsByStatusAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            SigningSession existingSigningSession = CreateSigningSession(DateTimeOffset.UtcNow);
            SigningSession otherStatusSession = CreateSigningSession(DateTimeOffset.UtcNow);
            otherStatusSession.TenantId = existingSigningSession.TenantId;
            otherStatusSession.Status = SigningSessionStatus.InProgress;
            SigningSession otherTenantSession = CreateSigningSession(DateTimeOffset.UtcNow);
            await storageBroker.InsertSigningSessionAsync(existingSigningSession, cancellationToken);
            await storageBroker.InsertSigningSessionAsync(otherStatusSession, cancellationToken);
            await storageBroker.InsertSigningSessionAsync(otherTenantSession, cancellationToken);

            // when
            List<SigningSession> actualSigningSessions =
                await storageBroker.SelectSigningSessionsByStatusAsync(
                    existingSigningSession.TenantId, existingSigningSession.Status, cancellationToken);

            // then
            actualSigningSessions.Should().ContainSingle()
                .Which.Id.Should().Be(existingSigningSession.Id);
        }

        private static ProviderRequest CreateProviderRequest(DateTimeOffset createdDate)
        {
            // Whole seconds, because PostgreSQL stores fewer decimals than .NET keeps.
            DateTimeOffset storedDate =
                DateTimeOffset.FromUnixTimeSeconds(createdDate.ToUnixTimeSeconds());

            return new ProviderRequest
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                ProviderName = "DocuSeal",
                Reference = null,
                CreatedDate = storedDate,
                UpdatedDate = storedDate
            };
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSelectProviderRequestByIdAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ProviderRequest existingProviderRequest = CreateProviderRequest(DateTimeOffset.UtcNow);
            await storageBroker.InsertProviderRequestAsync(existingProviderRequest, cancellationToken);

            // when
            ProviderRequest actualProviderRequest =
                await storageBroker.SelectProviderRequestByIdAsync(
                    existingProviderRequest.Id, cancellationToken);

            ProviderRequest missingProviderRequest =
                await storageBroker.SelectProviderRequestByIdAsync(
                    Guid.NewGuid(), cancellationToken);

            // then
            actualProviderRequest.Should().BeEquivalentTo(existingProviderRequest);
            missingProviderRequest.Should().BeNull();
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldUpdateProviderRequestAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ProviderRequest storageProviderRequest = CreateProviderRequest(DateTimeOffset.UtcNow);
            await storageBroker.InsertProviderRequestAsync(storageProviderRequest, cancellationToken);
            ProviderRequest providerRequest = storageProviderRequest.DeepClone();
            providerRequest.Reference = "42";
            providerRequest.UpdatedDate = DateTimeOffset.UtcNow;

            // when
            await storageBroker.UpdateProviderRequestAsync(providerRequest, storageProviderRequest, cancellationToken);

            ProviderRequest actualProviderRequest =
                await storageBroker.ProviderRequests.SingleAsync(
                    storedProviderRequest => storedProviderRequest.Id == providerRequest.Id, cancellationToken);

            // then
            actualProviderRequest.Reference.Should().Be(providerRequest.Reference);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldThrowConcurrencyExceptionOnUpdateIfProviderRequestWasUpdatedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ProviderRequest storageProviderRequest = CreateProviderRequest(DateTimeOffset.UtcNow);
            await storageBroker.InsertProviderRequestAsync(storageProviderRequest, cancellationToken);
            ProviderRequest providerRequest = storageProviderRequest.DeepClone();
            providerRequest.Reference = "42";
            providerRequest.UpdatedDate = DateTimeOffset.UtcNow;
            await storageBroker.UpdateProviderRequestAsync(providerRequest, storageProviderRequest, cancellationToken);

            // when
            ValueTask<ProviderRequest> updateProviderRequestTask =
                storageBroker.UpdateProviderRequestAsync(providerRequest, storageProviderRequest, cancellationToken);

            // then
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(updateProviderRequestTask.AsTask);
        }
    }
}
