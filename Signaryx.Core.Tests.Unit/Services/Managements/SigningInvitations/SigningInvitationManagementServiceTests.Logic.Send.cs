// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.SigningInvitations;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Managements.SigningInvitations
{
    public partial class SigningInvitationManagementServiceTests
    {
        [Fact]
        public async Task ShouldSendDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningInvitation inputSigningInvitation = CreateRandomSigningInvitation();
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            Document expectedInputDocument =
                CreateExpectedDocument(inputSigningInvitation, randomDateTimeOffset);

            Document storedDocument = CreateRandom<Document>();

            SigningSession expectedInputSigningSession =
                CreateExpectedSigningSession(inputSigningInvitation, storedDocument, randomDateTimeOffset);

            List<Participant> expectedInputParticipants =
                CreateExpectedParticipants(inputSigningInvitation, randomDateTimeOffset);

            List<SignatureField> expectedInputSignatureFields =
                CreateExpectedSignatureFields(inputSigningInvitation, randomDateTimeOffset);

            SigningSession createdSigningSession = expectedInputSigningSession.DeepClone();
            SigningSession sentSigningSession = CreateRandom<SigningSession>();
            SigningSession expectedSigningSession = sentSigningSession.DeepClone();

            var expectedSigningAction = new SigningAction
            {
                TenantId = inputSigningInvitation.TenantId,
                SigningSessionId = inputSigningInvitation.Id,
                ActorId = inputSigningInvitation.SentBy
            };

            var sequence = new MockSequence();

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signingRequestCoordinationServiceMock.InSequence(sequence).Setup(service =>
                service.EnsureDocumentAsync(
                    It.Is(SameAs(expectedInputDocument)),
                    inputSigningInvitation.Content,
                    randomCancellationToken))
                        .ReturnsAsync(storedDocument);

            this.signingRequestCoordinationServiceMock.InSequence(sequence).Setup(service =>
                service.CreateSigningSessionAsync(
                    It.Is(SameAs(expectedInputSigningSession)),
                    It.Is(SameAs(expectedInputParticipants)),
                    It.Is(SameAs(expectedInputSignatureFields)),
                    randomCancellationToken))
                        .ReturnsAsync(createdSigningSession);

            this.signingRequestCoordinationServiceMock.InSequence(sequence).Setup(service =>
                service.StartSigningSessionAsync(
                    It.Is(SameAs(expectedSigningAction)), randomCancellationToken))
                        .ReturnsAsync(sentSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingInvitationManagementService.SendDocumentAsync(
                    inputSigningInvitation, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.EnsureDocumentAsync(
                    It.Is(SameAs(expectedInputDocument)),
                    inputSigningInvitation.Content,
                    randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.CreateSigningSessionAsync(
                    It.Is(SameAs(expectedInputSigningSession)),
                    It.Is(SameAs(expectedInputParticipants)),
                    It.Is(SameAs(expectedInputSignatureFields)),
                    randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.StartSigningSessionAsync(
                    It.Is(SameAs(expectedSigningAction)), randomCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSendDocumentThroughProviderAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningInvitation inputSigningInvitation = CreateRandomSigningInvitation(providerName: GetRandomString());
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            Document expectedInputDocument =
                CreateExpectedDocument(inputSigningInvitation, randomDateTimeOffset);

            Document storedDocument = CreateRandom<Document>();

            SigningSession expectedInputSigningSession =
                CreateExpectedSigningSession(inputSigningInvitation, storedDocument, randomDateTimeOffset);

            List<Participant> expectedInputParticipants =
                CreateExpectedParticipants(inputSigningInvitation, randomDateTimeOffset);

            List<SignatureField> expectedInputSignatureFields =
                CreateExpectedSignatureFields(inputSigningInvitation, randomDateTimeOffset);

            SigningSession createdSigningSession = expectedInputSigningSession.DeepClone();
            SigningSession sentSigningSession = CreateRandom<SigningSession>();
            SigningSession expectedSigningSession = sentSigningSession.DeepClone();

            var expectedSigningAction = new SigningAction
            {
                TenantId = inputSigningInvitation.TenantId,
                SigningSessionId = inputSigningInvitation.Id,
                ActorId = inputSigningInvitation.SentBy
            };

            var sequence = new MockSequence();

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signingRequestCoordinationServiceMock.InSequence(sequence).Setup(service =>
                service.EnsureDocumentAsync(
                    It.Is(SameAs(expectedInputDocument)),
                    inputSigningInvitation.Content,
                    randomCancellationToken))
                        .ReturnsAsync(storedDocument);

            this.signingRequestCoordinationServiceMock.InSequence(sequence).Setup(service =>
                service.CreateSigningSessionAsync(
                    It.Is(SameAs(expectedInputSigningSession)),
                    It.Is(SameAs(expectedInputParticipants)),
                    It.Is(SameAs(expectedInputSignatureFields)),
                    randomCancellationToken))
                        .ReturnsAsync(createdSigningSession);

            this.providerSigningCoordinationServiceMock.InSequence(sequence).Setup(service =>
                service.SendSigningSessionAsync(
                    It.Is(SameAs(expectedSigningAction)), randomCancellationToken))
                        .ReturnsAsync(sentSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingInvitationManagementService.SendDocumentAsync(
                    inputSigningInvitation, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.EnsureDocumentAsync(
                    It.Is(SameAs(expectedInputDocument)),
                    inputSigningInvitation.Content,
                    randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.CreateSigningSessionAsync(
                    It.Is(SameAs(expectedInputSigningSession)),
                    It.Is(SameAs(expectedInputParticipants)),
                    It.Is(SameAs(expectedInputSignatureFields)),
                    randomCancellationToken),
                        Times.Once);

            this.providerSigningCoordinationServiceMock.Verify(service =>
                service.SendSigningSessionAsync(
                    It.Is(SameAs(expectedSigningAction)), randomCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        private static Document CreateExpectedDocument(
            SigningInvitation signingInvitation,
            DateTimeOffset currentDate)
        {
            return new Document
            {
                Id = signingInvitation.DocumentId,
                TenantId = signingInvitation.TenantId,
                OriginalDocumentId = signingInvitation.DocumentId,
                Version = 1,
                Name = signingInvitation.DocumentName,
                ContentType = "application/pdf",
                CreatedDate = currentDate
            };
        }

        private static SigningSession CreateExpectedSigningSession(
            SigningInvitation signingInvitation,
            Document document,
            DateTimeOffset currentDate)
        {
            return new SigningSession
            {
                Id = signingInvitation.Id,
                TenantId = signingInvitation.TenantId,
                DocumentId = document.Id,
                DocumentHash = document.Hash,
                Status = SigningSessionStatus.Created,
                ExpirationDate = signingInvitation.ExpirationDate,
                ProviderName = signingInvitation.ProviderName,
                CreatedBy = signingInvitation.SentBy,
                CreatedDate = currentDate,
                UpdatedDate = currentDate
            };
        }

        private static List<Participant> CreateExpectedParticipants(
            SigningInvitation signingInvitation,
            DateTimeOffset currentDate)
        {
            return signingInvitation.Signers.Select(signer => new Participant
            {
                Id = signer.Id,
                TenantId = signingInvitation.TenantId,
                SigningSessionId = signingInvitation.Id,
                Name = signer.Name,
                Email = signer.Email,
                Role = signer.Role,
                SigningOrder = signer.SigningOrder,
                RequiresCode = signer.RequiresCode,
                Status = ParticipantStatus.Pending,
                CreatedDate = currentDate
            }).ToList();
        }

        private static List<SignatureField> CreateExpectedSignatureFields(
            SigningInvitation signingInvitation,
            DateTimeOffset currentDate)
        {
            return signingInvitation.Signers.SelectMany(signer =>
                signer.Places.Select(place => new SignatureField
                {
                    Id = place.Id,
                    TenantId = signingInvitation.TenantId,
                    SigningSessionId = signingInvitation.Id,
                    ParticipantId = signer.Id,
                    PageNumber = place.PageNumber,
                    Left = place.Left,
                    Top = place.Top,
                    Width = place.Width,
                    Height = place.Height,
                    CreatedDate = currentDate
                })).ToList();
        }
    }
}
